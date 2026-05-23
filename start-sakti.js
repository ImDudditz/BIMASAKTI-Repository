const http = require('http');
const { spawn, exec } = require('child_process');
const fs = require('fs');
const path = require('path');
const net = require('net');

const PORT = 4000;
let backendProcess = null;
let frontendProcess = null;
let logClients = [];

// Helper to push logs via Server-Sent Events (SSE)
function broadcastLog(source, text) {
    const formatted = `[${new Date().toLocaleTimeString()}] [${source}] ${text}`;
    logClients.forEach(res => {
        res.write(`data: ${JSON.stringify({ source, text: formatted })}\n\n`);
    });
}

// Check if a local port is listening
function checkPort(port, callback) {
    const tester = net.createServer()
        .once('error', () => callback(true)) // Port is active / in use
        .once('listening', () => tester.once('close', () => callback(false)).close())
        .listen(port);
}

// Start the Backend API child process
function startBackend() {
    if (backendProcess) return;

    broadcastLog('SYSTEM', 'Initiating ASP.NET Core SAKTI Web API...');
    const backendDir = path.join(__dirname, 'Backend');
    
    backendProcess = spawn('dotnet', ['run', '--urls=http://localhost:5000'], {
        cwd: backendDir,
        shell: true
    });

    backendProcess.stdout.on('data', data => {
        broadcastLog('API-BACKEND', data.toString().trim());
    });

    backendProcess.stderr.on('data', data => {
        broadcastLog('API-ERROR', data.toString().trim());
    });

    backendProcess.on('close', code => {
        broadcastLog('SYSTEM', `Backend process exited with code ${code}`);
        backendProcess = null;
    });
}

// Start the Frontend SPA child process
function startFrontend() {
    if (frontendProcess) return;

    broadcastLog('SYSTEM', 'Initiating Vite Vue 3 SPA...');
    const frontendDir = path.join(__dirname, 'Frontend');

    frontendProcess = spawn('npm', ['run', 'dev'], {
        cwd: frontendDir,
        shell: true
    });

    frontendProcess.stdout.on('data', data => {
        broadcastLog('VITE-FRONTEND', data.toString().trim());
    });

    frontendProcess.stderr.on('data', data => {
        broadcastLog('VITE-ERROR', data.toString().trim());
    });

    frontendProcess.on('close', code => {
        broadcastLog('SYSTEM', `Frontend process exited with code ${code}`);
        frontendProcess = null;
    });
}

// Kill both child processes
function stopServices() {
    broadcastLog('SYSTEM', 'Terminating background runtimes...');
    if (backendProcess) {
        // Kill process tree on Windows using taskkill
        exec(`taskkill /pid ${backendProcess.pid} /f /t`, () => {
            backendProcess = null;
            broadcastLog('SYSTEM', 'Backend API closed successfully.');
        });
    }
    if (frontendProcess) {
        exec(`taskkill /pid ${frontendProcess.pid} /f /t`, () => {
            frontendProcess = null;
            broadcastLog('SYSTEM', 'Vite Vue Frontend closed successfully.');
        });
    }
}

// Create HTTP Server
const server = http.createServer((req, res) => {
    // 1. Server-Sent Events for Live Logging Stream
    if (req.url === '/api/logs') {
        res.writeHead(200, {
            'Content-Type': 'text/event-stream',
            'Cache-Control': 'no-cache',
            'Connection': 'keep-alive'
        });
        logClients.push(res);
        req.on('close', () => {
            logClients = logClients.filter(c => c !== res);
        });
        return;
    }

    // 2. Start services request
    if (req.url === '/api/start' && req.method === 'POST') {
        startBackend();
        startFrontend();
        res.writeHead(200, { 'Content-Type': 'application/json' });
        res.end(JSON.stringify({ message: 'Services triggered.' }));
        return;
    }

    // 3. Stop services request
    if (req.url === '/api/stop' && req.method === 'POST') {
        stopServices();
        res.writeHead(200, { 'Content-Type': 'application/json' });
        res.end(JSON.stringify({ message: 'Services terminated.' }));
        return;
    }

    // 4. Status probe request
    if (req.url === '/api/status') {
        checkPort(5000, apiActive => {
            checkPort(5173, viteActive => {
                res.writeHead(200, { 'Content-Type': 'application/json' });
                res.end(JSON.stringify({
                    api: apiActive ? 'Online' : (backendProcess ? 'Starting' : 'Offline'),
                    frontend: viteActive ? 'Online' : (frontendProcess ? 'Starting' : 'Offline')
                }));
            });
        });
        return;
    }

    // 5. Host HTML GUI page
    if (req.url === '/' || req.url === '/launcher') {
        res.writeHead(200, { 'Content-Type': 'text/html' });
        res.end(getHtmlContent());
        return;
    }

    res.writeHead(404);
    res.end();
});

server.listen(PORT, () => {
    console.log(`Bimasakti Launcher GUI listening on http://localhost:${PORT}`);
    // Auto-boot both runtime servers programmatically on startup!
    startBackend();
    startFrontend();
});

// HTML Visual GUI layout with aesthetic Royale Windows XP Styling
function getHtmlContent() {
    return `<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>SAKTI Workspace Control Panel</title>
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&family=Outfit:wght@550;700;850&display=swap" rel="stylesheet">
    <style>
        :root {
            /* Aero-Lite Windows Color Palette */
            --bg-dark: #f3f4f6;
            --bg-card: #ffffff;
            --primary: #4a7ebb;
            --primary-glow: rgba(74, 126, 187, 0.15);
            --border-color: #d1d5db;
            --text-main: #1f2937;
            --text-muted: #6b7280;
            --green: #10b981;
            --red: #ef4444;
            --yellow: #f59e0b;
        }
        html { scroll-behavior: smooth; }
        * { box-sizing: border-box; margin: 0; padding: 0; }
        body {
            font-family: 'Inter', sans-serif;
            background-color: var(--bg-dark);
            color: var(--text-main);
            min-height: 100vh;
            padding: 40px 24px;
            overflow-x: hidden;
            position: relative;
        }
        body::before {
            content: "";
            position: absolute;
            width: 500px;
            height: 500px;
            border-radius: 50%;
            background: radial-gradient(circle, rgba(255,255,255,0.7) 0%, transparent 70%);
            top: -200px; left: -100px; z-index: -1; filter: blur(60px);
        }
        .container { max-width: 1000px; margin: 0 auto; }
        header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 40px;
            background: #e5e7eb;
            border-bottom: 2px solid #cbd5e1;
            border-top: 2px solid #f3f4f6;
            padding: 16px 24px;
            border-radius: 8px;
            box-shadow: 0 1px 3px rgba(0,0,0,0.05);
            color: var(--text-main);
        }
        h1 { font-family: 'Outfit', sans-serif; font-size: 1.6rem; letter-spacing: 0.02em; color: var(--text-main); }
        h1 span { color: var(--primary); font-weight: 750; }
        .grid { display: grid; grid-template-columns: 1fr 2fr; gap: 32px; }
        @media (max-width: 800px) { .grid { grid-template-columns: 1fr; } }
        
        /* Sidebar Layout */
        .glass-card {
            background: var(--bg-card);
            border: 1px solid var(--border-color);
            border-radius: 8px;
            padding: 24px;
            box-shadow: 0 1px 3px rgba(0,0,0,0.05);
            margin-bottom: 24px;
            transition: all 0.15s ease;
        }
        .glass-card:hover {
            border-color: #9ca3af;
            box-shadow: 0 4px 12px rgba(0,0,0,0.05);
        }
        .control-title {
            font-family: 'Outfit', sans-serif;
            font-size: 1.05rem;
            margin-bottom: 16px;
            border-bottom: 1px solid var(--border-color);
            padding-bottom: 8px;
            color: var(--text-main);
            font-weight: 750;
        }
        
        .status-row { display: flex; justify-content: space-between; align-items: center; margin-bottom: 14px; }
        .status-label { font-size: 0.85rem; color: var(--text-main); font-weight: 550; }
        .status-badge { display: inline-flex; align-items: center; gap: 6px; font-size: 0.78rem; font-weight: 700; padding: 4px 10px; border-radius: 20px; text-transform: uppercase; }
        .badge-Online { background: rgba(16, 185, 129, 0.15); color: #065f46; border: 1px solid #10b981; }
        .badge-Offline { background: rgba(239, 68, 68, 0.15); color: #991b1b; border: 1px solid #ef4444; }
        .badge-Starting { background: rgba(245, 158, 11, 0.15); color: #92400e; border: 1px solid #f59e0b; }
        
        /* Action buttons */
        .btn {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            width: 100%;
            padding: 14px;
            font-size: 0.95rem;
            font-weight: 600;
            border-radius: 10px;
            border: none;
            cursor: pointer;
            transition: all 0.2s ease;
            margin-bottom: 12px;
            text-decoration: none;
        }
        .btn-on {
            background: var(--green);
            color: white;
            border: 1px solid #047857;
            box-shadow: 0 1px 2px rgba(0,0,0,0.05);
        }
        .btn-on:hover {
            background: #059669;
            transform: translateY(-1px);
        }
        .btn-off {
            background: var(--red);
            color: white;
            border: 1px solid #b91c1c;
            box-shadow: 0 1px 2px rgba(0,0,0,0.05);
        }
        .btn-off:hover {
            background: #dc2626;
            transform: translateY(-1px);
        }
        
        .btn-link {
            background: #f9fafb;
            color: var(--text-main);
            border: 1px solid var(--border-color);
            box-shadow: 0 1px 2px rgba(0,0,0,0.05);
        }
        .btn-link:hover {
            background: #f3f4f6;
            border-color: #9ca3af;
        }
        
        /* Credentials copy helper */
        .cred-item {
            font-size: 0.8rem;
            margin-bottom: 10px;
            background: #f9fafb;
            padding: 8px 12px;
            border-radius: 6px;
            display: flex;
            justify-content: space-between;
            border: 1px solid var(--border-color);
        }
        .cred-role { font-weight: bold; color: var(--text-main); }
        .cred-copy { font-family: monospace; color: var(--text-muted); cursor: pointer; }
        .cred-copy:hover { color: var(--primary); font-weight: bold; }

        /* Terminal Logs Output */
        .terminal-container {
            display: flex;
            flex-direction: column;
            height: 530px;
            border-radius: 8px;
            border: 2px solid var(--border-color);
            box-shadow: 0 4px 12px rgba(0, 0, 0, 0.05);
            overflow: hidden;
        }
        .terminal-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            background: #e5e7eb;
            padding: 10px 16px;
            color: var(--text-main);
            border-bottom: 1px solid var(--border-color);
        }
        .term-dots { display: flex; gap: 6px; align-items: center; }
        .term-dot {
            width: 14px;
            height: 14px;
            border-radius: 50%;
            cursor: pointer;
        }
        .term-dot.r { background: var(--red); }
        .term-dot.y { background: var(--yellow); }
        .term-dot.g { background: var(--green); }
        .term-clear { font-size: 0.75rem; color: var(--text-muted); cursor: pointer; border: none; background: transparent; text-decoration: underline; }
        .term-clear:hover { color: var(--text-main); }
        
        .terminal-body {
            flex: 1;
            background: #ffffff;
            padding: 16px;
            font-family: 'Consolas', 'Courier New', monospace;
            font-size: 0.82rem;
            color: #111827;
            overflow-y: auto;
            line-height: 1.5;
            word-break: break-all;
            white-space: pre-wrap;
            box-shadow: inset 0 1px 3px rgba(0,0,0,0.05);
            scroll-behavior: smooth;
        }
        
        .log-line { margin-bottom: 4px; border-left: 2px solid var(--primary); padding-left: 8px; animation: slideIn 0.15s ease forwards; }
        .log-SYSTEM { color: #1e3a8a; border-color: #1e3a8a; font-weight: bold; }
        .log-API-BACKEND { color: #0f766e; border-color: #0f766e; }
        .log-VITE-FRONTEND { color: #059669; border-color: #059669; }
        .log-API-ERROR, .log-VITE-ERROR { color: #dc2626; border-color: #dc2626; }
 
        @keyframes slideIn { from { opacity: 0; transform: translateY(4px); } to { opacity: 1; transform: translateY(0); } }
    </style>
</head>
<body>
    <div class="container">
        <header>
            <h1>SAKTI <span>WORKSPACE CONTROL PANEL</span></h1>
            <span class="status-badge" style="background: var(--primary-glow); border-color: var(--primary); color: var(--primary);">V1.4 Stable</span>
        </header>

        <div class="grid">
            <!-- Sidebar Controls -->
            <div class="sidebar">
                <div class="glass-card">
                    <h3 class="control-title">System Monitors</h3>
                    <div class="status-row">
                        <span class="status-label">SAKTI Web API (Port 5000)</span>
                        <span id="lbl-api" class="status-badge badge-Offline">Offline</span>
                    </div>
                    <div class="status-row">
                        <span class="status-label">Vite Vue SPA (Port 5173)</span>
                        <span id="lbl-frontend" class="status-badge badge-Offline">Offline</span>
                    </div>
                </div>

                <div class="glass-card">
                    <h3 class="control-title">Control Operations</h3>
                    <button class="btn btn-on" onclick="controlSystem('start')">Power On Sakti Services</button>
                    <button class="btn btn-off" onclick="controlSystem('stop')">Power Off System</button>
                </div>

                <div class="glass-card">
                    <h3 class="control-title">Repository Portals</h3>
                    <a href="http://localhost:5173" target="_blank" class="btn btn-link">🌐 Open Web Portal</a>
                    <a href="http://localhost:5000/scalar/v1" target="_blank" class="btn btn-link">🔮 Open Scalar API Reference</a>
                </div>

                <div class="glass-card">
                    <h3 class="control-title">Seeded Credentials</h3>
                    <div class="cred-item">
                        <span class="cred-role">✍️ Staff:</span>
                        <span class="cred-copy" onclick="copyText('staff')">staff / password</span>
                    </div>
                    <div class="cred-item">
                        <span class="cred-role">🔍 Superior:</span>
                        <span class="cred-copy" onclick="copyText('superior')">superior / password</span>
                    </div>
                    <div class="cred-item">
                        <span class="cred-role">💼 Customer:</span>
                        <span class="cred-copy" onclick="copyText('customer')">customer / password</span>
                    </div>
                </div>
            </div>

            <!-- Terminal Area -->
            <div class="terminal-container">
                <div class="terminal-header">
                    <div class="term-dots">
                        <span class="term-dot r"></span>
                        <span class="term-dot y"></span>
                        <span class="term-dot g"></span>
                    </div>
                    <button class="term-clear" onclick="clearLogs()">Clear Console</button>
                </div>
                <div id="term-body" class="terminal-body">
                    <div class="log-line log-SYSTEM">Control Panel Initialized. Launching background runtime servers automatically...</div>
                </div>
            </div>
        </div>
    </div>

    <script>
        function copyText(role) {
            const val = role === 'staff' ? 'staff' : (role === 'superior' ? 'superior' : 'customer');
            navigator.clipboard.writeText(val);
            alert('Copied credential string: ' + val);
        }

        function clearLogs() {
            document.getElementById('term-body').innerHTML = '<div class="log-line log-SYSTEM">Console cleared.</div>';
        }

        async function controlSystem(action) {
            try {
                await fetch('/api/' + action, { method: 'POST' });
            } catch (e) {
                console.error(e);
            }
        }

        // Poll statuses of background ports
        async function updateStatus() {
            try {
                const response = await fetch('/api/status');
                const data = await response.json();
                
                const apiLabel = document.getElementById('lbl-api');
                const ftLabel = document.getElementById('lbl-frontend');

                apiLabel.className = 'status-badge badge-' + data.api;
                apiLabel.textContent = data.api;

                ftLabel.className = 'status-badge badge-' + data.frontend;
                ftLabel.textContent = data.frontend;
            } catch (e) {
                console.error('Status check fail:', e);
            }
        }

        // Setup SSE (Server-Sent Events) live log stream
        const eventSource = new EventSource('/api/logs');
        eventSource.onmessage = function(event) {
            const data = JSON.parse(event.data);
            const body = document.getElementById('term-body');
            
            const line = document.createElement('div');
            line.className = 'log-line log-' + data.source;
            line.textContent = data.text;
            
            body.appendChild(line);
            body.scrollTop = body.scrollHeight; // Auto-scroll to bottom
        };

        setInterval(updateStatus, 2000);
        updateStatus();
    </script>
</body>
</html>`;
}
