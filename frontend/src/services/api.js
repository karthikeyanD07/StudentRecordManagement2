import axios from 'axios';
const api=axios.create({baseURL:(typeof window!=='undefined'&&window.__API_BASE_URL__)||'',timeout:10000,headers:{'Content-Type':'application/json'}});
api.interceptors.request.use(config=>{const token=sessionStorage.getItem('accessToken');if(token)config.headers.Authorization=`Bearer ${token}`;return config;});
api.interceptors.response.use(r=>r,e=>{if(e.response?.status===401){sessionStorage.removeItem('accessToken');sessionStorage.removeItem('currentUser');window.dispatchEvent(new Event('auth:expired'));}return Promise.reject(e);});
export default api;
