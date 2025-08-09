import { createRouter, createWebHistory } from 'vue-router'
import DefaultLayout from '@/components/layouts/DefaultLayout.vue'
import HomePage from '../views/HomeView.vue'
import Login from '../views/LoginView.vue'
import Register from '../views/RegisterView.vue'
import MyOrderView from '../views/MyOrderView.vue'

const routes = [
    {
        path: '/',
        component: DefaultLayout,
        children: [
            { path: '', name: 'Home', component: HomePage },
            {
                path: 'orders',
                name: 'Orders',
                component: MyOrderView,
                meta: { requiresAuth: true, roles: ['Customer'] }
            },
            {
                path: 'admin',
                name: 'Admin',
                component: () => import('../views/AdminDasboard.vue'),
                meta: { requiresAuth: true, roles: ['Admin'] }
            }
        ]
    },
    { path: '/login', name: 'Login', component: Login },
    { path: '/register', name: 'Register', component: Register }
]

const router = createRouter({
    history: createWebHistory(),
    routes
})

router.beforeEach((to, from, next) => {
    const token = localStorage.getItem('token')
    const user = JSON.parse(localStorage.getItem('user') || 'null') // { id, name, role }

    // Chưa đăng nhập mà đòi vào route cần login
    if (to.meta.requiresAuth && !token) {
        return next('/login')
    }

    // Nếu đã đăng nhập
    if (token && user) {
        // Nếu đang ở login hoặc register → điều hướng theo role
        if (to.path === '/login' || to.path === '/register') {
            if (user.role === 'Admin') {
                return next('/admin')
            } else {
                return next('/')
            }
        }

        // Nếu route có yêu cầu role mà user không thuộc role đó
        if (Array.isArray(to.meta.roles) && !(to.meta.roles as string[]).includes(user.role)) {
            if (user.role === 'Admin') {
                return next('/admin')
            } else {
                return next('/')
            }
        }
    }

    next()
})

export default router
