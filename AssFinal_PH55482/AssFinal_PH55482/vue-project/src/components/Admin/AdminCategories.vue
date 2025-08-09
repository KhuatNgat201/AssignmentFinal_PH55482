<template>
    <div>
        <h4>📂 Danh mục món</h4>

        <div class="input-group mb-3">
            <input v-model="newCategory.name" placeholder="Tên danh mục" class="form-control" />
            <button class="btn btn-primary" @click="addCategory">➕ Thêm</button>
        </div>

        <table class="table table-bordered">
            <thead><tr><th>ID</th><th>Tên danh mục</th><th>Hành động</th></tr></thead>
            <tbody>
                <tr v-for="cat in categories" :key="cat.id">
                    <td>{{ cat.id }}</td>
                    <td><input v-model="cat.name" class="form-control" /></td>
                    <td>
                        <button class="btn btn-success btn-sm" @click="updateCategory(cat)">💾</button>
                        <button class="btn btn-danger btn-sm" @click="deleteCategory(cat.id)">🗑️</button>
                    </td>
                </tr>
            </tbody>
        </table>
    </div>
</template>

<script setup>
    import { ref, onMounted } from 'vue'
    import api from '../../utils/axios'

    const categories = ref([])
    const newCategory = ref({ name: '' })

    const load = async () => {
        const res = await api.get('/api/categories')
        categories.value = res.data
    }

    const addCategory = async () => {
        await api.post('/api/categories', newCategory.value)
        newCategory.value.name = ''
        await load()
    }

    const updateCategory = async (cat) => {
        await api.put(`/api/categories/${cat.id}`, cat)
    }

    const deleteCategory = async (id) => {
        if (confirm('Xoá danh mục này?')) {
            await api.delete(`/api/categories/${id}`)
            await load()
        }
    }

    onMounted(load)
</script>
