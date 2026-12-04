import api from './api';

test('central API client has a bounded request timeout',()=>{expect(api.defaults.timeout).toBe(10000)});

test('attaches the current bearer token to protected requests',()=>{
 sessionStorage.setItem('accessToken','test-token');
 const handler=api.interceptors.request.handlers[0].fulfilled;
 const config=handler({headers:{}});
 expect(config.headers.Authorization).toBe('Bearer test-token');
 sessionStorage.removeItem('accessToken');
});

test('clears stale client credentials after an unauthorized response',async()=>{
 sessionStorage.setItem('accessToken','expired-token');
 sessionStorage.setItem('currentUser',JSON.stringify({id:1,designation:'Student'}));
 const handler=api.interceptors.response.handlers[0].rejected;
 const dispatch=jest.spyOn(window,'dispatchEvent');
 const error={response:{status:401}};
 await expect(handler(error)).rejects.toBe(error);
 expect(sessionStorage.getItem('accessToken')).toBeNull();
 expect(sessionStorage.getItem('currentUser')).toBeNull();
 expect(dispatch).toHaveBeenCalled();
 dispatch.mockRestore();
});
