// ══════════════════════════════════════════════════════════════════════════════
// part-helpers.js — Shared UI utilities for the Overview Part page
//
// NOTE: apiFetch() and showToast() are already defined globally in _Layout.cshtml.
//       Do NOT redefine them here.
// ══════════════════════════════════════════════════════════════════════════════

// ── Loading / Error states ────────────────────────────────────────────────────
function showContent(html) {
    document.getElementById('main-loading').classList.add('hidden');
    const el = document.getElementById('main-list');
    el.innerHTML = html;
    el.classList.remove('hidden');
}

function showError(msg) {
    document.getElementById('main-loading').classList.add('hidden');
    const el = document.getElementById('main-list');
    el.innerHTML = `
        <div class="text-center py-24 bg-white rounded-2xl border border-gray-200">
            <div class="text-5xl mb-4">⚠️</div>
            <p class="text-red-500 font-medium mb-3">${msg}</p>
            <a href="javascript:history.back()"
               class="inline-flex items-center gap-2 text-sm font-semibold px-4 py-2 rounded-xl border-2 border-gray-200
                      hover:border-cyan-300 hover:text-cyan-700 transition-all text-gray-600">
                ← Quay lại
            </a>
        </div>`;
    el.classList.remove('hidden');
}

// ── Detail / List navigation ──────────────────────────────────────────────────
function switchToDetail(html) {
    document.getElementById('main-list').classList.add('hidden');
    const detail = document.getElementById('main-detail');
    detail.innerHTML = html;
    detail.classList.remove('hidden');
    window.scrollTo({ top: 0, behavior: 'smooth' });
}

function backToList() {
    selectedGroup = null;
    examAnswers   = {};
    examSubmitted = false;
    if (activeRecognizer) { activeRecognizer.stop(); activeRecognizer = null; }
    document.getElementById('main-detail').classList.add('hidden');
    document.getElementById('main-detail').innerHTML = '';
    document.getElementById('main-list').classList.remove('hidden');
    window.scrollTo({ top: 0, behavior: 'smooth' });
}
