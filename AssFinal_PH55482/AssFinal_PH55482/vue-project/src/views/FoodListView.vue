<template>
    <div class="container">
        <h2>🍔 Danh sách món ăn</h2>

        <!-- Tìm kiếm và lọc -->
        <input v-model="keyword" @input="fetchProducts" placeholder="🔍 Tìm kiếm..." class="form-control my-2" />
        <select v-model="selectedCategory" @change="fetchProducts" class="form-select mb-3">
            <option value="">Tất cả danh mục</option>
            <option v-for="c in categories" :key="c.id" :value="c.id">{{ c.name }}</option>
        </select>

        <div class="row">
            <div v-for="item in products" :key="item.id" class="col-md-4">
                <div class="card mb-3">
                    <div class="card-body">
                        <h5>{{ item.name }}</h5>
                        <p>{{ item.description }}</p>
                        <p>💵 {{ item.price }} VNĐ</p>
                        <button class="btn btn-success" @click="addToCart(item)">Chọn món</button>
                    </div>
                </div>
            </div>
        </div>

        <div class="mt-4" v-if="cart.length > 0">
            <h4>🛒 Giỏ hàng</h4>
            <ul class="list-group mb-3">
                <li v-for="item in cart" :key="item.id" class="list-group-item d-flex justify-content-between">
                    {{ item.name }} x{{ item.quantity }}
                    <span>{{ item.price * item.quantity }} VNĐ</span>
                </li>
            </ul>
            <button class="btn btn-primary" @click="placeOrder">Đặt hàng</button>
        </div>
    </div>
</template>

<script setup>
    import { ref, onMounted } from 'vue'
    import api from '../utils/axios'
    import { useUserStore } from '../stores/user'

    const keyword = ref('')
    const selectedCategory = ref('')
    const categories = ref([])
    const products = ref([])
    const cart = ref([])
    const userStore = useUserStore()

    // 🟨 Lấy danh sách danh mục (cho dropdown)
    const fetchCategories = async () => {
        const res = await api.get('/api/categories')
        categories.value = res.data
    }

    // 🟩 Lấy danh sách sản phẩm theo keyword + category
    const fetchProducts = async () => {
        const res = await api.get('/api/products/search', {
            params: {
                keyword: keyword.value,
                categoryId: selectedCategory.value || undefined
            }
        })
        products.value = res.data
    }

    // Giỏ hàng
    const addToCart = (product) => {
        const existing = cart.value.find(x => x.id === product.id)
        if (existing) {
            existing.quantity += 1
        } else {
            cart.value.push({ ...product, quantity: 1 })
        }
    }

    const placeOrder = async () => {
        if (!userStore.user) return alert('Bạn phải đăng nhập để đặt hàng')

        try {
            const order = {
                userId: userStore.user.userId,
                orderDate: new Date().toISOString(),
                status: 'Pending',
                orderDetails: cart.value.map(item => ({
                    productId: item.id,
                    quantity: item.quantity,
                    unitPrice: item.price
                }))
            }

            await api.post('/api/orders', order)
            alert('🎉 Đặt hàng thành công!')
            cart.value = []
        } catch (err) {
            alert('❌ Lỗi khi đặt hàng!')
            console.error(err)
        }
    }

    // Khi component load
    onMounted(() => {
        fetchCategories()
        fetchProducts()
    })
</script>
