"""End-to-end smoke test against a disposable local SQLite database."""
import html
import http.cookiejar
import os
import pathlib
import re
import secrets
import socket
import subprocess
import tempfile
import time
import urllib.error
import urllib.parse
import urllib.request

ROOT = pathlib.Path(__file__).resolve().parents[1]
APP = ROOT / "src" / "EchoScribe"
with socket.socket() as sock:
    sock.bind(("127.0.0.1", 0))
    port = sock.getsockname()[1]
base = f"http://127.0.0.1:{port}"
password = secrets.token_urlsafe(24)

with tempfile.TemporaryDirectory() as temp:
    env = os.environ.copy()
    env.update(ASPNETCORE_ENVIRONMENT="Development", ECHOSCRIBE_ADMIN_PASSWORD=password, ECHOSCRIBE_ADMIN_USERNAME="test-author",
               ECHOSCRIBE_DB=str(pathlib.Path(temp) / "test.db"), ECHOSCRIBE_SEED_DEMO="false")
    dotnet = os.environ.get("DOTNET", "dotnet")
    proc = subprocess.Popen([dotnet, "run", "--no-build", "--project", str(APP), "--urls", base],
                            stdout=subprocess.DEVNULL, env=env)
    opener = urllib.request.build_opener(urllib.request.HTTPCookieProcessor(http.cookiejar.CookieJar()))
    def request(path, data=None):
        raw = urllib.parse.urlencode(data).encode() if data is not None else None
        try:
            with opener.open(base+path, raw, timeout=3) as response:
                return response.status, response.read().decode(), response.geturl()
        except urllib.error.HTTPError as response:
            return response.code, response.read().decode(), response.geturl()
    def get(path):
        status, content, url = request(path)
        assert status == 200, (path,status)
        return content,url
    def token(content):
        return html.unescape(re.search(r'name="__RequestVerificationToken"[^>]*value="([^"]+)"', content).group(1))
    try:
        for i in range(100):
            try:
                get("/")
                break
            except (OSError, AssertionError):
                if proc.poll() is not None: raise RuntimeError("App exited")
                time.sleep(.2)
        else: raise RuntimeError("App did not start")
        # Anonymous readers cannot enter studio or see drafts.
        login, url = get("/studio")
        assert "/studio/login" in url
        assert request("/studio/save", {"Title":"Unauthorized"})[2].startswith(base+"/studio/login") or request("/studio/save", {"Title":"Unauthorized"})[0] == 400
        assert request("/studio/login", {"username":"test-author","password":password})[0] == 400
        login, _ = get("/studio/login")
        status, data, url = request("/studio/login", {"username":"wrong-user","password":password,"__RequestVerificationToken":token(login)})
        assert status == 200 and "Incorrect username or password" in data
        login, _ = get("/studio/login")
        status, data, url = request("/studio/login", {"username":"test-author","password":password,"__RequestVerificationToken":token(login)})
        assert status == 200 and "Your studio" in data
        editor,_=get("/studio/edit")
        payload={"Id":0,"Title":"Test article","Summary":"A sample","Markdown":"# A heading\n\n**Bold**","Tags":"Testing, .NET","intent":"save","__RequestVerificationToken":token(editor)}
        status, studio,_=request("/studio/save",payload)
        assert status==200 and "Draft saved" in studio
        assert request("/posts/test-article")[0]==404
        assert "Test article" not in get("/")[0]
        edit_path=re.search(r'href="(/studio/edit/\d+)"',studio).group(1)
        editor,_=get(edit_path)
        post_id=edit_path.rsplit("/",1)[1]
        status, rendered,_=request("/studio/preview",{"markdownText":"**Bold**\n\n<script>alert(1)</script>\n\n[bad](javascript:alert(1))","__RequestVerificationToken":token(editor)})
        assert status==200 and "<strong>Bold</strong>" in rendered
        assert "<script" not in rendered and 'href="javascript:' not in rendered
        payload.update(Id=post_id,intent="publish",__RequestVerificationToken=token(editor))
        assert "Published changes saved" in request("/studio/save",payload)[1]
        assert "<strong>Bold</strong>" in get("/posts/test-article")[0]
        assert "Test article" in get("/?q=sample")[0]
        assert "Test article" in get("/?tag=Testing")[0]
        assert "Test article" not in get("/?q=unrelated")[0]
        editor,_=get(edit_path)
        payload.update(intent="unpublish",__RequestVerificationToken=token(editor))
        assert request("/studio/save",payload)[0]==200
        assert request("/posts/test-article")[0]==404
        studio,_=get("/studio")
        assert request(f"/studio/delete/{post_id}",{"__RequestVerificationToken":token(studio)})[0]==200
        assert "Test article" not in get("/studio")[0]
        print("PASS: authentication, CSRF, draft privacy, Markdown sanitization, publishing, search, tags, unpublishing, deletion")
    finally:
        proc.terminate()
        proc.wait(timeout=15)
