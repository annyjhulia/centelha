import { createReadStream, statSync } from 'node:fs';
import { createServer } from 'node:http';
import { extname, join, normalize, resolve } from 'node:path';
import { createGzip } from 'node:zlib';

const root = resolve(process.argv[2] ?? '.');
const port = Number(process.argv[3] ?? 4173);

const mimeTypes = new Map([
  ['.html', 'text/html; charset=utf-8'],
  ['.js', 'text/javascript; charset=utf-8'],
  ['.css', 'text/css; charset=utf-8'],
  ['.json', 'application/json; charset=utf-8'],
  ['.ico', 'image/x-icon'],
  ['.png', 'image/png'],
  ['.jpg', 'image/jpeg'],
  ['.jpeg', 'image/jpeg'],
  ['.webp', 'image/webp'],
]);

function resolveRequestPath(url) {
  const pathname = decodeURIComponent(new URL(url, 'http://localhost').pathname);
  const relative = normalize(pathname).replace(/^(\.\.[/\\])+/, '');
  const target = resolve(join(root, relative));

  if (!target.startsWith(root)) {
    return null;
  }

  try {
    const stats = statSync(target);
    if (stats.isDirectory()) {
      return join(target, 'index.html');
    }
    return target;
  } catch {
    return join(root, 'index.html');
  }
}

createServer((req, res) => {
  const filePath = resolveRequestPath(req.url ?? '/');
  if (!filePath) {
    res.writeHead(403);
    res.end('Forbidden');
    return;
  }

  let stats;
  try {
    stats = statSync(filePath);
  } catch {
    res.writeHead(404);
    res.end('Not found');
    return;
  }

  const ext = extname(filePath);
  const headers = {
    'Content-Type': mimeTypes.get(ext) ?? 'application/octet-stream',
    'Cache-Control': ext === '.html' ? 'no-cache' : 'public, max-age=31536000, immutable',
  };

  const acceptsGzip = req.headers['accept-encoding']?.includes('gzip') === true;
  const shouldGzip = acceptsGzip && ['.html', '.js', '.css', '.json'].includes(ext);

  if (shouldGzip) {
    res.writeHead(200, {
      ...headers,
      'Content-Encoding': 'gzip',
      Vary: 'Accept-Encoding',
    });
    createReadStream(filePath)
      .on('error', (err) => { res.destroy(err); })
      .pipe(createGzip())
      .on('error', (err) => { res.destroy(err); })
      .pipe(res);
    return;
  }

  res.writeHead(200, {
    ...headers,
    'Content-Length': stats.size,
  });
  createReadStream(filePath)
    .on('error', (err) => { res.destroy(err); })
    .pipe(res);
}).listen(port, '127.0.0.1', () => {
  console.log(`Serving ${root} at http://127.0.0.1:${port}`);
});
