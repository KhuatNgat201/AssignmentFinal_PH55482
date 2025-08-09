<!-- views/LoginView.vue -->
<template>
    <div class="login-form">
        <h2>Đăng nhập</h2>
        <input v-model="email" placeholder="Email" />
        <input v-model="password" type="password" placeholder="Mật khẩu" />
        <button @click="login">Đăng nhập</button>
    </div>
</template>

<script setup>
    import { ref } from 'vue'
    import api from '@/utils/axios'
    import { useRouter } from 'vue-router'
    import { useUserStore } from '@/stores/user'

    const email = ref('')
    const password = ref('')
    const router = useRouter()
    const userStore = useUserStore()

    const login = async () => {
        if (!email.value || !password.value) {
            alert('Vui lòng nhập email và mật khẩu')
            return
        }

        try {
            const res = await api.post('/users/login', {
                email: email.value,
                passwordHash: password.value
            })

            const user = res.data
            //userStore.setUser(user, 'fake_token_xyz', user.role) // Giả lập token

            //alert('✅ Đăng nhập thành công!')
            //if (user.role === 'Admin') router.push('/admin')
            //else router.push('/')
            const user = res.data

            // 👇 Thêm đoạn kiểm tra này
            console.log('👉 User sau khi đăng nhập:', user)
            console.log('👉 Vai trò (role):', user.role)

            userStore.setUser(user, 'fake_token_xyz', user.role) // Giả lập token

            alert('✅ Đăng nhập thành công!')
            if (user.role === 'Admin') router.push('/admin')
            else router.push('/')
        } catch (err) {
            alert('❌ Sai email hoặc mật khẩu')
        }
    }
</script>
