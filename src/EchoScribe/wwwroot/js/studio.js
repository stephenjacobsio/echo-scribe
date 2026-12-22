document.querySelectorAll('.delete-form').forEach(form => form.addEventListener('submit', event => {
  if (!confirm('Delete this post permanently?')) event.preventDefault();
}));
const editor = document.querySelector('#post-editor');
if (editor) {
  const input = document.querySelector('#markdown');
  const preview = document.querySelector('#preview');
  let timer, request;
  const render = async () => {
    request?.abort();
    const current = new AbortController();
    request = current;
    const data = new FormData();
    data.set('__RequestVerificationToken', editor.querySelector('[name=__RequestVerificationToken]').value);
    data.set('markdownText', input.value);
    try {
      const response = await fetch('/studio/preview', {method:'POST', body:data, signal:current.signal});
      if (!response.ok || response.redirected) throw Error('Preview unavailable');
      const html = await response.text();
      if (!current.signal.aborted) preview.innerHTML = html || '<p class="muted">Your preview will appear here.</p>';
    } catch(error) { if (!current.signal.aborted) preview.textContent = 'Preview unavailable. Your writing is still here.'; }
  };
  input.addEventListener('input', () => { clearTimeout(timer); timer=setTimeout(render, 250); });
  render();
}
