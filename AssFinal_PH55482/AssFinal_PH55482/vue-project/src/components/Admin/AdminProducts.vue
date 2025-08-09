<template>
    <div>
        <h4>📦 Quản lý Sản phẩm</h4>

        <div class="d-flex gap-2 mb-3 flex-wrap">
            <input v-model="newProduct.name" placeholder="Tên món" class="form-control" />
            <input v-model="newProduct.price" type="number" placeholder="Giá" class="form-control" />
            <select v-model="newProduct.categoryId" class="form-select">
                <option v-for="c in categories" :value="c.id" :key="c.id">{{ c.name }}</option>
            </select>
            <input type="file" @change="uploadImage" class="form-control" />
            <button class="btn btn-primary" @click="addProduct">➕ Thêm</button>
        </div>

        <table class="table table-bordered">
            <thead>
                <tr>
                    <th>ID</th>
                    <th>Tên</th>
                    <th>Giá</th>
                    <th>Danh mục</th>
                    <th>Ảnh</th>
                    <th>Hành động</th>
                </tr>
            </thead>
            <tbody>
                <tr v-for="p in products" :key="p.id">
                    <td>{{ p.id }}</td>
                    <td><input v-model="p.name" class="form-control" /></td>
                    <td><input v-model="p.price" type="number" class="form-control" /></td>
                    <td>
                        <select v-model="p.categoryId" class="form-select">
                            <option v-for="c in categories" :value="c.id">{{ c.name }}</option>
                        </select>
                    </td>
                    <td>
                        <img :src="p.image" v-if="p.image" width="60" class="mb-1" />
                        <input type="file" @change="(e) => uploadImageEdit(e, p)" class="form-control" />
                    </td>
                    <td>
                        <button class="btn btn-success btn-sm" @click="updateProduct(p)">💾</button>
                        <button class="btn btn-danger btn-sm" @click="deleteProduct(p.id)">🗑️</button>
                    </td>
                </tr>
            </tbody>
        </table>
    </div>
</template>

<script setup>
    import { ref, onMounted } from 'vue'
    import api from '../../utils/axios'

    const products = ref([])
    const categories = ref([])
    const newProduct = ref({ name: '', price: 0, categoryId: 0, image: '' })

    const load = async () => {
        const resPro = await api.get('/api/products')
        const resCat = await api.get('/api/categories')
        products.value = resPro.data
        categories.value = resCat.data
    }

    const addProduct = async () => {
        await api.post('/api/products', newProduct.value)
        newProduct.value = { name: '', price: 0, categoryId: 0, image: '' }
        await load()
    }

    const updateProduct = async (p) => {
        await api.put(`/api/products/${p.id}`, p)
        alert('✔️ Cập nhật thành công')
    }

    const deleteProduct = async (id) => {
        if (confirm('Xoá món này?')) {
            await api.delete(`/api/products/${id}`)
            await load()
        }
    }

    const uploadImage = async (event) => {
        const file = event.target.files[0]
        if (!file) return

        const formData = new FormData()
        formData.append('file', file)

        const res = await api.post('/api/upload', formData, {
            headers: { 'Content-Type': 'multipart/form-data' }
        })

        newProduct.value.image = res.data.imageUrl
    }

    const uploadImageEdit = async (event, p) => {
        const file = event.target.files[0]
        if (!file) return

        const formData = new FormData()
        formData.append('file', file)

        const res = await api.post('/api/upload', formData, {
            headers: { 'Content-Type': 'multipart/form-data' }
        })

        p.image = res.data.imageUrl
    }

    onMounted(load)
</script>
