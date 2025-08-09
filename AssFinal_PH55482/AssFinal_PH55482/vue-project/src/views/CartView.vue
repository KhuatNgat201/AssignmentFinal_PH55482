<template>
    <div>
        <h3>🛒 Giỏ hàng của bạn</h3>
        <table class="table">
            <thead>
                <tr><th>Món</th><th>Giá</th><th>Số lượng</th><th>Thành tiền</th><th></th></tr>
            </thead>
            <tbody>
                <tr v-for="item in cart" :key="item.id">
                    <td>{{ item.product.name }}</td>
                    <td>{{ item.product.price }} đ</td>
                    <td><input type="number" v-model.number="item.quantity" @change="updateQuantity(item)" /></td>
                    <td>{{ item.product.price * item.quantity }} đ</td>
                    <td><button class="btn btn-danger btn-sm" @click="removeItem(item.id)">🗑️</button></td>
                </tr>
            </tbody>
        </table>
        <div class="text-end fw-bold">Tổng: {{ total }} đ</div>
    </div>
</template>

<script setup>import { ref, onMounted, computed } from 'vue'
import api from '../utils/axios'

const userId = 1 // hoặc lấy từ store / localStorage
const cart = ref([])

const loadCart = async () => {
  const res = await api.get(`/api/cart/${userId}`)
  cart.value = res.data
}

const updateQuantity = async (item) => {
  await api.put(`/api/cart/${item.id}`, item)
}

const removeItem = async (id) => {
  await api.delete(`/api/cart/${id}`)
  await loadCart()
}

const total = computed(() => cart.value.reduce((sum, item) => sum + item.product.price * item.quantity, 0))

onMounted(loadCart)</script>

