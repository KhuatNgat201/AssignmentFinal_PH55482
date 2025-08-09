<script setup lang="ts">
    import { onMounted, ref } from 'vue'
    //import TheWelcome from '../components/TheWelcome.vue'
    import api from '../utils/axios'
    //import { useCartStore } from '../stores/cart'

    const foods = ref([])
    const cart = useCartStore()

    onMounted(async () => {
        const res = await api.get('/api/products')
        foods.value = res.data
    })

    const addToCart = (food) => {
        cart.addItem(food)
        alert('Added to cart!')
    }
</script>

<template>
    <div class="container">
        <h1>🍔 Danh sách món ăn</h1>
        <div v-if="foods.length === 0">Đang tải...</div>
        <div v-else class="row">
            <div class="col-4" v-for="food in foods" :key="food.id">
                <div class="card m-2 p-2">
                    <h5>{{ food.name }}</h5>
                    <p>{{ food.description }}</p>
                    <p><strong>{{ food.price.toLocaleString() }} VNĐ</strong></p>
                    <button @click="addToCart(food)">Thêm vào giỏ hàng</button>
                </div>
            </div>
        </div>
    </div>
</template>
