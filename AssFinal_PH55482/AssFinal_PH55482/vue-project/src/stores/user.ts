

//import { defineStore } from 'pinia'

//export const useUserStore = defineStore('user', {
//    state: () => ({
//        user: null,
//        token: '',
//        role: 'Guest', // Guest, Customer, Admin
//    }),
//    getters: {
//        isLoggedIn: (state) => !!state.user,
//        isCustomer: (state) => state.role === 'Customer'
//    },
//    actions: {
//        setUser(u: any, t: string, r: string) {
//            this.user = u
//            this.token = t
//            this.role = r
//        },
//        logout() {
//            this.user = null
//            this.token = ''
//            this.role = 'Guest'
//        }
//    }
//})
import { defineStore } from 'pinia'

export const useUserStore = defineStore('user', {
    state: () => ({
        user: JSON.parse(localStorage.getItem('user') || 'null'),
        token: localStorage.getItem('token') || '',
        role: localStorage.getItem('role') || 'Guest', // Guest, Customer, Admin
    }),
    getters: {
        isLoggedIn: (state) => !!state.token && !!state.user,
        isCustomer: (state) => state.role === 'Customer',
        isAdmin: (state) => state.role === 'Admin'
    },
    actions: {
        setUser(u: any, t: string, r: string) {
            this.user = u
            this.token = t
            this.role = r

            // Lưu vào localStorage
            localStorage.setItem('user', JSON.stringify(u))
            localStorage.setItem('token', t)
            localStorage.setItem('role', r)
        },
        logout() {
            this.user = null
            this.token = ''
            this.role = 'Guest'

            // Xóa localStorage
            localStorage.removeItem('user')
            localStorage.removeItem('token')
            localStorage.removeItem('role')
        }
    }
})





