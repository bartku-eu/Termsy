// Test fixture only: loopback, ephemeral keys, no OS shell and no exec handler.
const { generateKeyPairSync } = require('node:crypto');
const { Server, utils } = require(process.argv[2]);
let input = '';
process.stdin.on('data', chunk => {
  input += chunk;
  if (!input.includes('\n')) return;
  const config = JSON.parse(input.slice(0, input.indexOf('\n')));
  process.stdin.removeAllListeners('data');
  const key = generateKeyPairSync('rsa', { modulusLength: 2048 }).privateKey.export({ type:'pkcs1',format:'pem' });
  const clientKey = utils.parseKey(config.clientKey);
  const server = new Server({ hostKeys:[key] }, client => {
    client.on('error', () => {});
    client.on('authentication', ctx => {
      if (ctx.username !== 'termsy-test') return ctx.reject(['password','publickey']);
      if (ctx.method === 'password' && ctx.password === config.password) return ctx.accept();
      if (ctx.method === 'publickey' && ctx.key.data.equals(clientKey.getPublicSSH()) && (!ctx.signature || clientKey.verify(ctx.blob,ctx.signature,ctx.hashAlgo))) return ctx.accept();
      ctx.reject(['password','publickey']);
    });
    client.on('ready', () => client.on('session', accept => {
      const session = accept(); let stream;
      session.on('pty', (accept, reject, info) => info.term === 'xterm-256color' ? accept() : reject());
      session.on('shell', accept => {
        stream = accept(); stream.write('\x1b[32mready ą\x1b[0m\r\n');
        stream.on('data', bytes => stream.write(bytes.length === 1 && bytes[0] === 3 ? '^C\r\n' : bytes));
      });
      session.on('window-change', (accept, reject, info) => { if(accept) accept();if(stream) stream.write(`resize:${info.cols},${info.rows}\r\n`); });
    }));
  });
  server.listen(0,'127.0.0.1',()=>process.stdout.write(JSON.stringify({port:server.address().port})+'\n'));
});
