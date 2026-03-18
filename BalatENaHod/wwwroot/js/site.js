// tiny helper: auto-hide toast
(function () {
  const toast = document.querySelector('.toast-box');
  if (!toast) return;

  setTimeout(() => {
    toast.style.transition = 'all 250ms ease';
    toast.style.opacity = '0';
    toast.style.transform = 'translateY(-4px)';
    setTimeout(() => toast.remove(), 300);
  }, 2600);
})();

// Kahoot-style quiz interactions (no backend dependencies)
(function () {
  const form = document.getElementById('kahootForm');
  if (!form) return;

  const answerInput = document.getElementById('Answer');
  const answers = Array.from(document.querySelectorAll('.kahoot-answer'));

  let submitted = false;

  const submitWith = (key) => {
    if (submitted) return;
    submitted = true;

    if (answerInput) answerInput.value = key || '';

    // lock so people don't spam clicks / double submit
    answers.forEach((b) => {
      b.disabled = true;
      b.classList.add('locked');
    });

    form.submit();
  };

  answers.forEach((btn) => {
    btn.addEventListener('click', () => {
      const key = btn.getAttribute('data-answer') || '';
      btn.classList.add('selected');
      submitWith(key);
    });
  });

  // =========================
  // Timer (accurate, no drift)
  // =========================
  const timerEl = document.querySelector('.kahoot-timer');
  const bar = document.querySelector('.kahoot-timer-bar');
  const secondsLabel = document.querySelector('.kahoot-seconds'); // optional
  if (!timerEl || !bar) return;

  const totalSec = parseInt(timerEl.getAttribute('data-seconds') || '60', 10);
  const totalMs = Math.max(1, totalSec) * 1000;

  bar.style.width = '100%';

  const start = performance.now();

  const loop = () => {
    if (submitted) return;

    const now = performance.now();
    const elapsed = now - start;
    const remaining = Math.max(0, totalMs - elapsed);
    const pct = (remaining / totalMs) * 100;

    bar.style.width = pct + '%';

    if (secondsLabel) {
      secondsLabel.textContent = String(Math.ceil(remaining / 1000));
    }

    if (remaining <= 0) {
      submitWith(''); // time up => submit empty (counts as wrong)
      return;
    }

    requestAnimationFrame(loop);
  };

  requestAnimationFrame(loop);
})();
