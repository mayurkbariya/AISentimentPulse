/* ============================================
   SENTIMENTPULSE - Dashboard JavaScript
   ============================================ */

Chart.defaults.color = 'rgba(255, 255, 255, 0.7)';
Chart.defaults.borderColor = 'rgba(255, 255, 255, 0.08)';
Chart.defaults.font.family = "'Inter', sans-serif";

const COLORS = {
    purple: '#6c5ce7', purpleLight: 'rgba(108, 92, 231, 0.2)',
    green: '#00b894', greenLight: 'rgba(0, 184, 148, 0.2)',
    red: '#ff7675', redLight: 'rgba(255, 118, 117, 0.2)',
    blue: '#54a0ff', amber: '#fdcb6e', teal: '#00cec9',
    text: 'rgba(255, 255, 255, 0.7)', muted: 'rgba(255, 255, 255, 0.45)',
    border: 'rgba(255, 255, 255, 0.08)'
};

function initDashboardCharts(data) {
    const doughnutCtx = document.getElementById('doughnutChart');
    if (doughnutCtx) {
        new Chart(doughnutCtx, {
            type: 'doughnut',
            data: { labels: ['Positive','Negative','Neutral'], datasets: [{ data: [data.positive, data.negative, data.neutral], backgroundColor: [COLORS.green, COLORS.red, COLORS.amber], borderWidth: 0, hoverOffset: 8 }] },
            options: { responsive: true, maintainAspectRatio: true, plugins: { legend: { position: 'bottom', labels: { padding: 16, usePointStyle: true, pointStyle: 'circle' } } }, cutout: '65%', animation: { animateRotate: true, duration: 1500 } }
        });
    }
    const trendCtx = document.getElementById('trendChart');
    if (trendCtx) {
        new Chart(trendCtx, {
            type: 'line',
            data: { labels: data.dailyTrend.map(t => t.label), datasets: [{ label: 'Sentiment Score', data: data.dailyTrend.map(t => t.value), borderColor: COLORS.purple, backgroundColor: 'rgba(108,92,231,0.1)', fill: true, tension: 0.4, pointBackgroundColor: COLORS.purple, pointBorderColor: '#fff', pointBorderWidth: 2, pointRadius: 4, pointHoverRadius: 6 }] },
            options: { responsive: true, maintainAspectRatio: true, plugins: { legend: { display: false } }, scales: { y: { beginAtZero: true, max: 100, grid: { color: COLORS.border }, ticks: { callback: v => v + '%' } }, x: { grid: { display: false } } }, animation: { duration: 1500 } }
        });
    }
    const barCtx = document.getElementById('barChart');
    if (barCtx && data.categories) {
        new Chart(barCtx, {
            type: 'bar',
            data: { labels: data.categories, datasets: [{ label: 'Positive', data: data.categoryPositive, backgroundColor: COLORS.green, borderRadius: 4, borderSkipped: false }, { label: 'Negative', data: data.categoryNegative, backgroundColor: COLORS.red, borderRadius: 4, borderSkipped: false }] },
            options: { responsive: true, maintainAspectRatio: true, plugins: { legend: { position: 'bottom', labels: { padding: 12, usePointStyle: true, pointStyle: 'circle' } } }, scales: { y: { beginAtZero: true, grid: { color: COLORS.border }, ticks: { stepSize: 10 } }, x: { grid: { display: false } } }, animation: { duration: 1200 } }
        });
    }
    const gaugeCtx = document.getElementById('gaugeChart');
    if (gaugeCtx) {
        const sat = data.overallSatisfaction || 78;
        const v = sat / 100;
        const c = v >= 0.8 ? COLORS.green : v >= 0.6 ? COLORS.amber : COLORS.red;
        new Chart(gaugeCtx, {
            type: 'doughnut',
            data: { datasets: [{ data: [v, 1 - v], backgroundColor: [c, 'rgba(255,255,255,0.06)'], borderWidth: 0 }] },
            options: { responsive: true, maintainAspectRatio: true, circumference: 180, rotation: 270, cutout: '75%', plugins: { legend: { display: false }, tooltip: { enabled: false } }, animation: { animateRotate: true, duration: 2000 } }
        });
    }
}

function initAnalyticsCharts(data) {
    const dailyCtx = document.getElementById('dailyTrendChart');
    if (dailyCtx) {
        new Chart(dailyCtx, {
            type: 'line',
            data: { labels: data.dailyTrend.map(t => t.label), datasets: [{ label: 'Sentiment Score', data: data.dailyTrend.map(t => t.value), borderColor: COLORS.purple, backgroundColor: 'rgba(108,92,231,0.1)', fill: true, tension: 0.4, pointBackgroundColor: COLORS.purple, pointBorderColor: '#fff', pointBorderWidth: 2, pointRadius: 5, pointHoverRadius: 7 }] },
            options: { responsive: true, maintainAspectRatio: true, plugins: { legend: { display: false } }, scales: { y: { beginAtZero: true, max: 100, grid: { color: COLORS.border }, ticks: { callback: v => v + '%' } }, x: { grid: { display: false } } }, animation: { duration: 1500 } }
        });
    }
    const dCtx = document.getElementById('analyticsDoughnutChart');
    if (dCtx) {
        new Chart(dCtx, {
            type: 'doughnut',
            data: { labels: ['Positive','Negative','Neutral'], datasets: [{ data: [data.positive, data.negative, data.neutral], backgroundColor: [COLORS.green, COLORS.red, COLORS.amber], borderWidth: 0, hoverOffset: 8 }] },
            options: { responsive: true, maintainAspectRatio: true, plugins: { legend: { position: 'bottom', labels: { padding: 16, usePointStyle: true, pointStyle: 'circle' } } }, cutout: '60%', animation: { duration: 1500 } }
        });
    }
    const catCtx = document.getElementById('categoryChart');
    if (catCtx && data.categories) {
        new Chart(catCtx, {
            type: 'bar',
            data: { labels: data.categories, datasets: [{ label: 'Positive', data: data.categoryPositive, backgroundColor: COLORS.green, borderRadius: 4, borderSkipped: false }, { label: 'Negative', data: data.categoryNegative, backgroundColor: COLORS.red, borderRadius: 4, borderSkipped: false }] },
            options: { responsive: true, maintainAspectRatio: true, indexAxis: 'y', plugins: { legend: { position: 'bottom', labels: { padding: 12, usePointStyle: true, pointStyle: 'circle' } } }, scales: { x: { beginAtZero: true, grid: { color: COLORS.border }, stacked: true }, y: { grid: { display: false }, stacked: true } }, animation: { duration: 1200 } }
        });
    }
    const wCtx = document.getElementById('weeklyChart');
    if (wCtx) {
        new Chart(wCtx, {
            type: 'line',
            data: { labels: data.weeklyTrend.map(t => t.label), datasets: [{ label: 'Weekly Trend', data: data.weeklyTrend.map(t => t.value), borderColor: COLORS.teal, backgroundColor: 'rgba(0,206,201,0.1)', fill: true, tension: 0.4, pointBackgroundColor: COLORS.teal, pointBorderColor: '#fff', pointBorderWidth: 2, pointRadius: 4, pointHoverRadius: 6 }] },
            options: { responsive: true, maintainAspectRatio: true, plugins: { legend: { display: false } }, scales: { y: { beginAtZero: true, max: 100, grid: { color: COLORS.border }, ticks: { callback: v => v + '%' } }, x: { grid: { display: false } } }, animation: { duration: 1500 } }
        });
    }
}

let lottieInstance = null;

function startLottieAnimation() {
    const container = document.getElementById('lottieAnimation');
    if (!container || typeof lottie === 'undefined') return;
    try {
        lottieInstance = lottie.loadAnimation({
            container: container, renderer: 'svg', loop: true, autoplay: true,
            path: 'https://assets10.lottiefiles.com/packages/lf20_p1qi3jgi.json'
        });
    } catch(e) { console.log('Lottie unavailable'); }
}

function destroyLottieAnimation() {
    if (lottieInstance) { try { lottieInstance.destroy(); } catch(e) {} lottieInstance = null; }
}

function startAnalysis(event) {
    event.preventDefault();
    const text = document.getElementById('feedbackText')?.value?.trim();
    if (!text) return;
    const btn = document.getElementById('analyzeBtn');
    btn.disabled = true;
    btn.innerHTML = '<span class="material-icons-round" style="animation:spin 1s linear infinite">refresh</span> Analyzing...';
    document.getElementById('aiAnimation').style.display = 'block';
    document.getElementById('emptyState').style.display = 'none';
    document.getElementById('resultCard').style.display = 'none';
    startLottieAnimation();
    runTimelineAnimation(() => {
        destroyLottieAnimation();
        fetch('/Feedback/AnalyzeAjax', {
            method: 'POST', headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ text: text })
        })
        .then(res => res.json())
        .then(data => {
            document.getElementById('aiAnimation').style.display = 'none';
            document.getElementById('resultCard').style.display = 'block';
            document.getElementById('resultCard').innerHTML = buildResultCard(data);
            AOS.refresh();
            btn.disabled = false;
            btn.innerHTML = '<span class="material-icons-round">psychology</span> Analyze Sentiment';
        })
        .catch(err => {
            btn.disabled = false;
            btn.innerHTML = '<span class="material-icons-round">psychology</span> Analyze Sentiment';
            document.getElementById('aiAnimation').style.display = 'none';
            document.getElementById('emptyState').style.display = 'flex';
        });
    });
}

function runTimelineAnimation(callback) {
    const steps = document.querySelectorAll('.timeline-step');
    let currentStep = 0;
    const statusText = document.querySelector('.ai-status-text');
    const msgs = ['Loading review text...','Processing natural language...','Extracting key features...','Running ML prediction model...','Generating actionable insights...','Analysis complete!'];
    steps.forEach(s => { s.classList.remove('active','completed'); s.querySelector('.progress-bar').style.width = '0%'; });
    function advance() {
        if (currentStep >= steps.length) { if (callback) setTimeout(callback, 300); return; }
        if (currentStep > 0) { steps[currentStep-1].classList.remove('active'); steps[currentStep-1].classList.add('completed'); }
        steps[currentStep].classList.add('active');
        statusText.textContent = msgs[currentStep] || 'Processing...';
        setTimeout(() => { steps[currentStep].querySelector('.progress-bar').style.width = '100%'; }, 100);
        currentStep++;
        setTimeout(advance, currentStep === steps.length ? 600 : 800);
    }
    advance();
}

function buildResultCard(data) {
    const c = data.sentimentColor === 'success' ? 'success' : 'danger';
    return `<div class="result-card-inner result-${c === 'success' ? 'positive' : 'negative'}">
        <div class="result-header">
            <div class="result-sentiment-badge ${c}"><span class="material-icons-round">${data.sentimentIcon === 'emoji_happy' ? 'thumb_up' : 'thumb_down'}</span><span>${data.sentiment}</span></div>
            <div class="result-confidence">
                <div class="confidence-ring"><svg viewBox="0 0 36 36"><path class="ring-bg" d="M18 2.0845a15.9155 15.9155 0 0 1 0 31.831a15.9155 15.9155 0 0 1 0-31.831"/><path class="ring-fill ${c}" stroke-dasharray="${data.confidence},100" d="M18 2.0845a15.9155 15.9155 0 0 1 0 31.831a15.9155 15.9155 0 0 1 0-31.831"/><text x="18" y="20.5" class="ring-text">${data.confidence}%</text></svg></div>
                <span class="confidence-label">Confidence</span></div></div>
        <div class="result-details">
            <div class="detail-item"><span class="detail-label">Risk Level</span><span class="detail-value risk-${data.riskLevel.toLowerCase().replace(' ','-')}"><span class="material-icons-round">${data.riskLevel === 'Low' || data.riskLevel === 'Very Low' ? 'shield' : data.riskLevel === 'Critical' ? 'gpp_maybe' : 'warning'}</span>${data.riskLevel}</span></div>
            <div class="detail-item"><span class="detail-label">Recommendation</span><span class="detail-value recommendation-text"><span class="material-icons-round">lightbulb</span>${data.recommendation}</span></div></div>
        <div class="result-actions"><button class="btn btn-outline btn-sm" onclick="shareResult()"><span class="material-icons-round">share</span> Share</button><button class="btn btn-outline btn-sm" onclick="exportResult()"><span class="material-icons-round">download</span> Export</button></div></div>`;
}

function animateCounters() {
    document.querySelectorAll('[data-count]').forEach(el => {
        const target = parseFloat(el.dataset.count);
        const suffix = el.dataset.suffix || '';
        const duration = 1500;
        const start = performance.now();
        function update(now) {
            const p = Math.min((now - start) / duration, 1);
            const e = 1 - Math.pow(1 - p, 3);
            el.textContent = (Number.isInteger(target) ? Math.round(target * e) : (target * e).toFixed(1)) + suffix;
            if (p < 1) requestAnimationFrame(update);
        }
        requestAnimationFrame(update);
    });
}

function toggleSidebar() {
    var sidebar = document.getElementById('mainSidebar');
    var overlay = document.querySelector('.sidebar-overlay');
    var toggle = document.getElementById('sidebarToggle');
    var isOpen = sidebar.classList.contains('open');
    if (isOpen) {
        sidebar.classList.remove('open');
        overlay.classList.remove('active');
        if (toggle) toggle.setAttribute('aria-expanded', 'false');
    } else {
        sidebar.classList.add('open');
        overlay.classList.add('active');
        if (toggle) toggle.setAttribute('aria-expanded', 'true');
    }
}

function clearInput() { document.getElementById('feedbackText').value = ''; document.getElementById('charCount').textContent = '0'; }
function clearBatch() { document.getElementById('batchText').value = ''; document.getElementById('lineCount').textContent = '0'; }

function shareResult() {
    if (navigator.share) { navigator.share({ title: 'Sentiment Analysis Result', text: document.querySelector('.result-card-inner')?.innerText || '' }).catch(()=>{}); }
}

function exportResult() {
    const text = document.querySelector('.result-card-inner')?.innerText;
    if (text) { const b = new Blob([text], {type:'text/plain'}); const u = URL.createObjectURL(b); const a = document.createElement('a'); a.href = u; a.download = 'sentiment-analysis.txt'; a.click(); URL.revokeObjectURL(u); }
}

function escapeCsvValue(v) { return (v.includes(',')||v.includes('"')||v.includes('\n')) ? '"'+v.replace(/"/g,'""')+'"' : v; }

function exportBatch() {
    const rows = document.querySelectorAll('.batch-table tbody tr');
    let csv = '#,Feedback,Sentiment,Confidence\n';
    rows.forEach(r => {
        const c = r.querySelectorAll('td');
        csv += `${escapeCsvValue(c[0]?.textContent?.trim()||'')},${escapeCsvValue(c[1]?.textContent?.trim()||'')},${escapeCsvValue(c[2]?.textContent?.trim()||'')},${escapeCsvValue(c[3]?.textContent?.trim()||'')}\n`;
    });
    const b = new Blob([csv], {type:'text/csv;charset=utf-8;'}); const u = URL.createObjectURL(b);
    const a = document.createElement('a'); a.href = u; a.download = 'batch-analysis-results.csv'; a.click(); URL.revokeObjectURL(u);
}

document.addEventListener('DOMContentLoaded', function() {
    setTimeout(animateCounters, 300);
    document.querySelectorAll('.filter-btn').forEach(b => {
        b.addEventListener('click', function() { document.querySelectorAll('.filter-btn').forEach(x => x.classList.remove('active')); this.classList.add('active'); });
    });
    const ft = document.getElementById('feedbackText');
    if (ft) {
        ft.addEventListener('input', function() {
            const c = this.value.length;
            document.getElementById('charCount').textContent = c;
            if (c > 1000) { this.value = this.value.substring(0,1000); document.getElementById('charCount').textContent = 1000; }
        });
    }
    const bt = document.getElementById('batchText');
    if (bt) {
        bt.addEventListener('input', function() {
            document.getElementById('lineCount').textContent = this.value.split('\n').filter(l => l.trim().length > 0).length;
        });
    }
});

const style = document.createElement('style');
style.textContent = '@keyframes spin { from{transform:rotate(0deg)} to{transform:rotate(360deg)} }';
document.head.appendChild(style);
