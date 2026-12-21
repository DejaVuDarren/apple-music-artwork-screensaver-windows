const animationType = typeof window.animationType !== 'undefined' ? window.animationType : 0; // 0 = Flip, 1 = Flow
const configuredRows = Number.isInteger(window.rowCount) && window.rowCount >= 1 && window.rowCount <= 20 ? window.rowCount : 0;
const speedLevel = Number.isInteger(window.flipSpeed) && window.flipSpeed >= 1 && window.flipSpeed <= 5 ? window.flipSpeed : 3;
const uiLanguage = window.uiLanguage === 1 ? 1 : 0; // 0 = zh-CN, 1 = en-US
const allowDuplicates = window.allowDuplicates === true;

const MAX_IMAGE_RETRIES = 3;

function shuffleArray(items) {
    const arr = [...items];
    for (let i = arr.length - 1; i > 0; i--) {
        const j = Math.floor(Math.random() * (i + 1));
        [arr[i], arr[j]] = [arr[j], arr[i]];
    }
    return arr;
}

const musicArtworks = shuffleArray(Array.isArray(window.localMusicArtworks) ? window.localMusicArtworks : []);
const activeArtworks = new Set();

let tiles = [];
let cols = 0;
let rows = 0;
let flowIntervals = [];
let flipIntervals = [];
let flipStartTimeouts = [];

function clearActiveTimers() {
    flowIntervals.forEach(clearInterval);
    flowIntervals = [];
    flipIntervals.forEach(clearInterval);
    flipIntervals = [];
    flipStartTimeouts.forEach(clearTimeout);
    flipStartTimeouts = [];
}

// Prefer artworks not currently displayed on screen when allowDuplicates is false;
// when true, allow repeats across the screen while avoiding repeating the exact same tile image if possible.
function getRandomArtwork(previousUrl) {
    if (musicArtworks.length === 0) return '';

    let available;
    if (allowDuplicates) {
        available = (previousUrl && musicArtworks.length > 1)
            ? musicArtworks.filter(url => url !== previousUrl)
            : musicArtworks;
    } else {
        available = musicArtworks.filter(url => !activeArtworks.has(url));
        if (available.length === 0) {
            available = musicArtworks;
        }
    }

    const candidate = available[Math.floor(Math.random() * available.length)];
    if (previousUrl) {
        activeArtworks.delete(previousUrl);
    }
    activeArtworks.add(candidate);
    return candidate;
}

function attachImageHandlers(img) {
    img.onload = () => {
        img.dataset.retries = '0';
        img.classList.add('loaded');
    };
    img.onerror = () => {
        const retries = Number(img.dataset.retries || '0');
        const failedSrc = img.getAttribute('data-original-src');
        if (failedSrc) {
            activeArtworks.delete(failedSrc);
        }
        if (retries >= MAX_IMAGE_RETRIES || musicArtworks.length <= 1) {
            return;
        }
        img.dataset.retries = String(retries + 1);
        img.classList.remove('loaded');
        const nextSrc = getRandomArtwork();
        if (nextSrc && nextSrc !== failedSrc) {
            img.src = nextSrc;
            img.setAttribute('data-original-src', nextSrc);
        }
    };
}

function initFlipGrid() {
    clearActiveTimers();
    activeArtworks.clear();

    const container = document.getElementById('mosaic-container');
    container.innerHTML = '';
    container.className = 'mosaic-container flip-mode';
    tiles = [];

    const width = window.innerWidth;
    const height = window.innerHeight;
    rows = configuredRows || Math.max(2, Math.round(height / 200));

    const avgColWidth = height / rows;
    cols = Math.max(1, Math.round(width / avgColWidth));

    for (let c = 0; c < cols; c++) {
        const columnEl = document.createElement('div');
        columnEl.className = 'mosaic-column music';
        container.appendChild(columnEl);

        for (let r = 0; r < rows; r++) {
            const tile = document.createElement('div');
            tile.className = 'tile';

            const inner = document.createElement('div');
            inner.className = 'tile-inner';

            const front = document.createElement('div');
            front.className = 'face front';
            const imgFront = document.createElement('img');
            const frontSrc = getRandomArtwork();
            attachImageHandlers(imgFront);
            imgFront.src = frontSrc;
            imgFront.setAttribute('data-original-src', frontSrc);
            front.appendChild(imgFront);

            const back = document.createElement('div');
            back.className = 'face back';
            const imgBack = document.createElement('img');
            const backSrc = getRandomArtwork();
            attachImageHandlers(imgBack);
            imgBack.src = backSrc;
            imgBack.setAttribute('data-original-src', backSrc);
            back.appendChild(imgBack);

            inner.appendChild(front);
            inner.appendChild(back);
            tile.appendChild(inner);
            columnEl.appendChild(tile);

            tiles.push({ el: tile, imgFront, imgBack, isFlipped: false });
        }
    }

    startFlipping();
}

function getFlowBaseDurationSeconds(level) {
    const durations = [55, 45, 35, 25, 16];
    return durations[level - 1] ?? 35;
}

function initFlowGrid() {
    clearActiveTimers();
    activeArtworks.clear();

    const container = document.getElementById('mosaic-container');
    container.innerHTML = '';
    container.className = 'mosaic-container flow-mode';

    const width = window.innerWidth;
    const height = window.innerHeight;
    rows = configuredRows || Math.max(2, Math.round(height / 200));
    const rowHeight = height / rows;
    const itemWidth = rowHeight;
    const itemsNeeded = Math.ceil(width / itemWidth) + 2;
    const baseDuration = getFlowBaseDurationSeconds(speedLevel);

    for (let r = 0; r < rows; r++) {
        const rowEl = document.createElement('div');
        rowEl.className = 'flow-row music';
        rowEl.style.height = `${rowHeight}px`;
        rowEl.style.position = 'relative';

        const duration = baseDuration + Math.random() * 4;

        for (let i = 0; i < itemsNeeded; i++) {
            spawnFlowTile(rowEl, itemWidth, width, duration, i * itemWidth - itemWidth);
        }

        const spawnInterval = (itemWidth / width) * duration * 1000;
        const intervalId = setInterval(() => {
            spawnFlowTile(rowEl, itemWidth, width, duration, -itemWidth);
        }, spawnInterval);
        flowIntervals.push(intervalId);

        container.appendChild(rowEl);
    }
}

function spawnFlowTile(rowEl, itemWidth, screenWidth, duration, startX) {
    const tile = document.createElement('div');
    tile.className = 'flow-tile';
    tile.style.width = `${itemWidth}px`;
    tile.style.height = '100%';
    tile.style.position = 'absolute';
    tile.style.left = '0';
    tile.style.top = '0';

    const img = document.createElement('img');
    const src = getRandomArtwork();
    attachImageHandlers(img);
    img.src = src;
    img.setAttribute('data-original-src', src);
    img.style.width = '100%';
    img.style.height = '100%';
    img.style.objectFit = 'cover';
    img.style.border = '1px solid rgba(0,0,0,0.5)';
    img.style.backgroundColor = '#222';

    tile.appendChild(img);
    rowEl.appendChild(tile);

    const speed = screenWidth / duration;
    const distanceToTravel = (screenWidth + itemWidth) - startX;
    const travelTime = distanceToTravel / speed;

    const anim = tile.animate([
        { transform: `translateX(${startX}px)` },
        { transform: `translateX(${screenWidth + itemWidth}px)` }
    ], {
        duration: travelTime * 1000,
        easing: 'linear',
        fill: 'forwards'
    });

    anim.onfinish = () => {
        activeArtworks.delete(img.getAttribute('data-original-src'));
        tile.remove();
    };
}

function flipRandomTile() {
    if (tiles.length === 0) return;
    const availableTiles = tiles.filter(t => !t.el.classList.contains('flipping'));
    if (availableTiles.length === 0) return;
    const tile = availableTiles[Math.floor(Math.random() * availableTiles.length)];

    tile.el.classList.add('flipping');
    tile.isFlipped = !tile.isFlipped;

    const targetImg = tile.isFlipped ? tile.imgFront : tile.imgBack;
    if (tile.isFlipped) {
        tile.el.classList.add('is-flipped');
    } else {
        tile.el.classList.remove('is-flipped');
    }

    setTimeout(() => {
        targetImg.classList.remove('loaded');
        const prevSrc = targetImg.getAttribute('data-original-src');
        const newSrc = getRandomArtwork(prevSrc);
        targetImg.src = newSrc;
        targetImg.setAttribute('data-original-src', newSrc);
    }, 300);

    setTimeout(() => {
        tile.el.classList.remove('flipping');
    }, 1200);
}

function startFlipping() {
    const flipCount = Math.max(1, Math.floor((cols * rows) / 20));
    let baseInterval = 1500;
    let randomRange = 1000;
    if (speedLevel === 1) { baseInterval = 4500; randomRange = 3000; }
    else if (speedLevel === 2) { baseInterval = 3000; randomRange = 2000; }
    else if (speedLevel === 4) { baseInterval = 750; randomRange = 500; }
    else if (speedLevel === 5) { baseInterval = 300; randomRange = 200; }

    for (let i = 0; i < flipCount; i++) {
        const timeoutId = setTimeout(() => {
            const intervalId = setInterval(flipRandomTile, baseInterval + Math.random() * randomRange);
            flipIntervals.push(intervalId);
        }, Math.random() * baseInterval);
        flipStartTimeouts.push(timeoutId);
    }
}

let resizeTimeout;
window.addEventListener('resize', () => {
    clearTimeout(resizeTimeout);
    resizeTimeout = setTimeout(() => {
        if (musicArtworks.length === 0) return;
        if (animationType === 1) initFlowGrid();
        else initFlipGrid();
    }, 500);
});

function init() {
    if (musicArtworks.length === 0) {
        const message = document.createElement('div');
        message.className = 'empty-artworks';
        message.textContent = uiLanguage === 1
            ? 'No album artwork found in the selected source. Open Screensaver Settings to check your Apple Music cache or image folder.'
            : '所选来源没有找到专辑封面。请打开屏保设置检查 Apple Music 缓存或图片文件夹。';
        document.body.appendChild(message);
        return;
    }
    if (animationType === 1) {
        initFlowGrid();
    } else {
        initFlipGrid();
    }
}

init();

// Allow exiting screensaver via key, click, or mouse move inside WebView2.
window.addEventListener('keydown', () => { if (window.chrome && window.chrome.webview) window.chrome.webview.postMessage('exit'); });
window.addEventListener('mousedown', () => { if (window.chrome && window.chrome.webview) window.chrome.webview.postMessage('exit'); });
window.addEventListener('mousemove', () => { if (window.chrome && window.chrome.webview) window.chrome.webview.postMessage('mousemove'); });
