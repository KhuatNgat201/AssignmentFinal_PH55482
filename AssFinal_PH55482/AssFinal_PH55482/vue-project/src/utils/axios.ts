import axios from 'axios'

const api = axios.create({
    baseURL: 'http://localhost:5050', // chỉnh theo cổng backend của bạn
    headers: {
        'Content-Type': 'application/json'
    }
})

export default api


// Có thể thêm interceptor nếu cần
// instance.interceptors.request.use(config => {
//   // gắn token nếu có
//   return config
// })

//export default instance

