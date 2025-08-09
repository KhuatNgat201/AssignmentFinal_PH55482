<template>
    <div>
        <h4>👤 Quản lý Người dùng</h4>

        <div class="mb-3 d-flex gap-2">
            <input v-model="newUser.fullName" placeholder="Tên đầy đủ" class="form-control" />
            <input v-model="newUser.email" placeholder="Email" class="form-control" />
            <input v-model="newUser.passwordHash" placeholder="Mật khẩu" class="form-control" />
            <select v-model="newUser.roleId" class="form-select">
                <option value="1">Customer</option>
                <option value="2">Admin</option>
            </select>
            <button @click="addUser" class="btn btn-primary">➕ Thêm</button>
        </div>

        <table class="table table-bordered">
            <thead><tr><th>ID</th><th>Họ tên</th><th>Email</th><th>Role</th><th>Hành động</th></tr></thead>
            <tbody>
                <tr v-for="u in users" :key="u.userId">
                    <td>{{ u.userId }}</td>
                    <td><input v-model="u.fullName" class="form-control" /></td>
                    <td><input v-model="u.email" class="form-control" /></td>
                    <td>
                        <select v-model="u.roleId" class="form-select">
                            <option value="1">Customer</option>
                            <option value="2">Admin</option>
                        </select>
                    </td>
                    <td>
                        <button @click="updateUser(u)" class="btn btn-success btn-sm">💾</button>
                        <button @click="deleteUser(u.userId)" class="btn btn-danger btn-sm">🗑️</button>
                    </td>
                </tr>
            </tbody>
        </table>
    </div>
</template>

<script setup>
    import { ref, onMounted } from 'vue'
    import api from '../../utils/axios'

    const users = ref([])
    const newUser = ref({
        fullName: '',
        email: '',
        passwordHash: '',
        roleId: 1
    })

    const load = async () => {
        const res = await api.get('/api/users')
        users.value = res.data
    }

    const addUser = async () => {
        await api.post('/api/users', newUser.value)
        newUser.value = { fullName: '', email: '', passwordHash: '', roleId: 1 }
        await load()
    }

    const updateUser = async (u) => {
        await api.put(`/api/users/${u.userId}`, u)
    }

    const deleteUser = async (id) => {
        if (confirm('Xác nhận xoá?')) {
            await api.delete(`/api/users/${id}`)
            await load()
        }
    }

    onMounted(load)
</script>
