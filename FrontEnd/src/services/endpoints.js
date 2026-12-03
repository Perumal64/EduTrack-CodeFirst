import api from './api';
const data = promise => promise.then(response => response.data);
export const authApi = {
  login: body => data(api.post('/Auth/login', body)),
  register: body => data(api.post('/Auth/register', body)),
  me: () => data(api.get('/Auth/me'))
};
export const categoryApi = { list: () => data(api.get('/Categories')) };
const crud = endpoint => ({
  list: params => data(api.get(endpoint, { params })),
  get: id => data(api.get(`${endpoint}/${id}`)),
  create: body => data(api.post(endpoint, body)),
  update: (id, body) => data(api.put(`${endpoint}/${id}`, body)),
  remove: id => data(api.delete(`${endpoint}/${id}`))
});
export const courseApi = crud('/Courses');
export const resourceApi = crud('/Resources');
export const dashboardApi = { get: () => data(api.get('/Dashboard')) };
