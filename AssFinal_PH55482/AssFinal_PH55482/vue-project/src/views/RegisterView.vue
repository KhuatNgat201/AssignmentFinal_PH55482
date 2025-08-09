<script setup>
    import { ref } from 'vue'
    import api from '../utils/axios'
    import { useRouter } from 'vue-router'

    const fullName = ref('')
    const email = ref('')
    const password = ref('')
    const router = useRouter()

    const register = async () => {
        try {
            const res = await api.post('/api/users', {
                fullName: fullName.value,
                email: email.value,
                passwordHash: password.value
            })
            alert('✅ Đăng ký thành công!')
            router.push('/login')
        } catch (err) {
            alert('❌ Lỗi đăng ký!')
            console.error(err)
        }
    }

</script>
