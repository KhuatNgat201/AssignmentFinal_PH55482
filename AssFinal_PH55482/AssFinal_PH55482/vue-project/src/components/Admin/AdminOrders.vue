<template>
    <div>
        <h4>🧾 Danh sách đơn hàng</h4>
        <table class="table table-hover">
            <thead>
                <tr><th>ID</th><th>Khách</th><th>Ngày</th><th>Trạng thái</th></tr>
            </thead>
            <tbody>
                <tr v-for="o in orders" :key="o.id">
                    <td>{{ o.id }}</td>
                    <td>{{ o.user?.fullName }}</td>
                    <td>{{ o.orderDate }}</td>
                    <td>
                        <select v-model="o.status" @change="updateStatus(o)">
                            <option value="Pending">Pending</option>
                            <option value="Confirmed">Confirmed</option>
                            <option value="Done">Done</option>
                        </select>
                    </td>
                </tr>
            </tbody>
        </table>
    </div>
</template>

<script setup>
import { onMounted, ref } from 'vue'
import api from '../../utils/axios'

const orders = ref([])

const load = async () => {
  const res = await api.get('/api/orders')
  orders.value = res.data
}

const updateStatus = async (order) => {
  await api.put(`/api/orders/${order.id}`, order)
}

onMounted(load)
</script>

