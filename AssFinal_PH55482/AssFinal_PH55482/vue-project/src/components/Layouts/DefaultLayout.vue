 <!--src/components/layouts/DefaultLayout.vue-->
<script setup lang="ts">
</script>

<template>
    <div class="layout">
        <header>
            <nav>
                <router-link to="/">Trang chủ</router-link> |
                <router-link to="/login" active-class="text-blue-500 font-bold">Đăng nhập</router-link> |
                <router-link to="/register">Đăng ký</router-link> |
                <router-link to="/orders">Đơn hàng</router-link> |
                <router-link to="/admin">Admin</router-link>
            </nav>
            
        </header>
        

        <main>
            🔥 Quan trọng: để hiển thị nội dung tương ứng với mỗi route
            <router-view />
        </main>
     </div>
</template>
