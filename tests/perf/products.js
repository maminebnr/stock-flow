import http from 'k6/http';
import { check } from 'k6';
export const options = {
    vus: 20, // 20 utilisateurs en parallèle
    duration: '30s',
    thresholds: {
        http_req_failed: ['rate<0.01'], // moins de 1 % d'erreurs
        http_req_duration: ['p(95)<200'], // 95 % des réponses sous 200 ms
    },
};
export default function () {
    const base = __ENV.BASE || 'http://localhost:5269';
    const page = Math.floor(Math.random() * 100) + 1;
    const res = http.get(`${base}/api/v1/products?page=${page}&pageSize=20`,
        { headers: { 'Accept-Encoding': 'br, gzip' }, tags: { name: 'GET /products' } });
    check(res, { 'status 200': (r) => r.status === 200 });
}