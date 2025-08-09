<template>
    <div class="container">
        <h2>🧾 Đơn hàng của tôi</h2>
        <div v-for="order in orders" :key="order.id" class="card mb-3">
            <div class="card-body">
                <h5>Đơn #{{ order.id }} – {{ order.status }}</h5>
                <p>📅 Ngày: {{ order.orderDate }}</p>
                <ul>
                    <li v-for="d in order.orderDetails" :key="d.id">
                        {{ d.product.name }} x{{ d.quantity }} – {{ d.unitPrice }} VNĐ
                    </li>
                </ul>
            </div>
        </div>
    </div>
</template>

<script setup>
import { onMounted, ref } from 'vue'
import api from '../utils/axios'
import { useUserStore } from '../stores/user'

const orders = ref([])
const userStore = useUserStore()

const loadOrders = async () => {
  const res = await api.get(`/api/orders/user/${userStore.user.userId}`)
  orders.value = res.data
}

onMounted(() => {
  loadOrders()
})
</script>

