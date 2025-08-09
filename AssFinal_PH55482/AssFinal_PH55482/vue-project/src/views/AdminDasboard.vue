<template>
  <div class="container mt-3">
    <h2>🛠️ Trang Quản Trị</h2>
    <ul class="nav nav-tabs my-3">
      <li class="nav-item">
        <a class="nav-link" :class="{ active: tab === 'products' }" @click="tab = 'products'">Sản phẩm</a>
      </li>
      <li class="nav-item">
        <a class="nav-link" :class="{ active: tab === 'categories' }" @click="tab = 'categories'">Danh mục</a>
      </li>
      <li class="nav-item">
        <a class="nav-link" :class="{ active: tab === 'users' }" @click="tab = 'users'">Người dùng</a>
      </li>
      <li class="nav-item">
        <a class="nav-link" :class="{ active: tab === 'orders' }" @click="tab = 'orders'">Đơn hàng</a>
      </li>
    </ul>

    <div v-if="tab === 'products'"><AdminProducts /></div>
    <div v-else-if="tab === 'categories'"><AdminCategories /></div>
    <div v-else-if="tab === 'users'"><AdminUsers /></div>
    <div v-else-if="tab === 'orders'"><AdminOrders /></div>
  </div>
</template>

<script setup>
import { ref } from 'vue'
import AdminProducts from '../components/admin/AdminProducts.vue'
import AdminCategories from '../components/admin/AdminCategories.vue'
import AdminUsers from '../components/admin/AdminUsers.vue'
import AdminOrders from '../components/admin/AdminOrders.vue'

const tab = ref('products')
</script>

