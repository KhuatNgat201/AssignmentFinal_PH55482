<template>
    <!--<nav class="navbar navbar-expand-lg navbar-dark bg-dark px-4">
        <router-link class="navbar-brand" to="/">🍔 FoodFast</router-link>
        <div class="collapse navbar-collapse">
            <ul class="navbar-nav me-auto">
                <li class="nav-item">
                    <router-link class="nav-link" to="/">Trang chủ</router-link>
                </li>
                <li class="nav-item">
                    <router-link class="nav-link" to="/cart">Giỏ hàng</router-link>
                </li>
                <li v-if="userStore.role === 'Admin'" class="nav-item">
                    <router-link class="nav-link" to="/admin">Quản trị</router-link>
                </li>
            </ul>
            <ul class="navbar-nav">
                <li v-if="!userStore.user" class="nav-item">
                    <router-link class="nav-link" to="/login">Đăng nhập</router-link>
                </li>
                <li v-if="!userStore.user" class="nav-item">
                    <router-link class="nav-link" to="/register">Đăng ký</router-link>
                </li>
                <li v-else class="nav-item dropdown">
                    <a class="nav-link dropdown-toggle"
                       href="#"
                       role="button"
                       data-bs-toggle="dropdown">
                        {{ userStore.user.fullName }}
                    </a>
                    <ul class="dropdown-menu dropdown-menu-end">
                        <li>
                            <a class="dropdown-item" href="#" @click="logout">Đăng xuất</a>
                        </li>
                    </ul>
                </li>
            </ul>
        </div>
    </nav>-->
    <header>
        <div class="header-container">
            <div class="logo">
                <img src="images/image.png" alt="Ảnh logo" style="max-width: 100%;height: 90px;">
            </div>
            <nav>
                <ul class="main-menu">
                    <li class="has-submenu">
                        <!-- <div class="dropdown">
                                <a href="#" class="dropbtn">SẢN PHẨM</a>
                                <div class="dropdown-content">
                                    <a href="#">Áo dài truyền thống</a>
                                     <a href="#">Áo dài truyền thống</a> -->
                        <!-- <a href="#">Áo dài cách tân</a>
                                    <a href="#">Áo dài cưới</a>
                                </div>
                        </div> -->
                    </li>
                    <li>
                        <a href="#">SẢN PHẨM MỚI</a>
                    </li>
                    <li>
                        <a href="#">SẢN PHẨM SALE</a>
                    </li>
                    <div class="dropdown">
                        <a href="#" class="dropbtn">BỘ SƯU TẬP </a>
                        <div class="dropdown-content">
                            <a href="#">Bộ sưu tập 2024</a>
                            <a href="#">Bộ sưu tập 2025</a>
                            <a href="#">Bộ sưu tập đặc biệt</a>
                        </div>
                    </div>
                </ul>
            </nav>
        </div>
        <div class="header-right">
            <div class="search-box">
                <input type="text" placeholder="Tìm kiếm...">
                <button>🔍</button>
            </div>

            <div class="nav-right">
                <a href="#" class="position-relative text-dark">🛒 Giỏ hàng </span></a>
                <a href="#" class="text-dark">👤 Tài khoản</a>
            </div>
        </div>
    </header>
</template>

<script setup>
    import { useUserStore } from '../stores/user'
    import { useRouter } from 'vue-router'

    const userStore = useUserStore()
    const router = useRouter()

    const logout = () => {
        userStore.logout()
        router.push('/login')
    }
    function goToRegister() {
        router.push('/register')
    }
</script>
<style>
    header {
        background: rgba(255, 192, 203, 0.355);
        padding: 20px 50px;
        border-bottom: 1px solid #eee;
        display: flex;
        align-items: center;
        gap: 30px;
    }

    .header-container {
        display: flex;
        align-items: center;
        justify-content: space-between;
        gap: 20px;
        flex-wrap: nowrap;
    }

    .left-header {
        display: flex;
        align-items: center;
        gap: 30px; /* điều chỉnh khoảng cách giữa logo và menu */
    }

    .logo {
        font-size: 30px;
        font-weight: bold;
        letter-spacing: 2px;
    }

    nav .main-menu {
        list-style: none;
        display: flex;
        align-items: center;
        gap: 20px;
    }

        nav .main-menu > li {
            position: relative;
        }

        nav .main-menu a {
            text-decoration: none;
            color: #333;
            font-size: 15px;
            font-weight: 500;
            padding: 10px;
        }

        nav .main-menu .submenu {
            position: absolute;
            top: 100%;
            left: 0;
            background: rgba(128, 128, 128, 0.466);
            border: 1px solid #ddd;
            display: none;
            flex-direction: column;
            min-width: 200px;
            box-shadow: 0 4px 8px rgba(0,0,0,0.05);
            z-index: 100;
        }

            nav .main-menu .submenu li {
                border-bottom: 1px solid #f2f2f2;
            }

                nav .main-menu .submenu li:last-child {
                    border-bottom: none;
                }

            nav .main-menu .submenu a {
                padding: 10px 15px;
                display: block;
                color: #333;
                font-size: 14px;
            }

    .has-submenu:hover .submenu {
        display: flex;
    }



    .header-right {
        display: flex;
        align-items: center;
        gap: 15px;
        margin-left: 170px;
    }

    .search-box {
        margin-left: 20px;
        display: flex;
        align-items: center;
        border: 3px solid rgba(128, 128, 128, 0.233);
        border-radius: 6px;
        overflow: hidden;
    }

        .search-box input {
            border: none;
            padding: 6px 10px;
            outline: none;
            width: 200px;
        }

        .search-box button {
            border: none;
            background-color: #fff;
            padding: 6px 10px;
            cursor: pointer;
            font-size: 17px;
        }

    .nav-right {
        display: flex;
        align-items: center;
        margin-right: 5px;
        gap: 20px;
        text-decoration: none;
    }

    .text-dark {
        text-decoration: none;
        color: black;
        margin-right: 20px;
    }

    .position-relative {
        text-decoration: none;
        /* margin-right: 30px; */
    }

    .icons a {
        margin-left: 25px;
        text-decoration: none;
        color: #333;
        font-size: 18px;
    }

    .dropdown {
        position: relative;
        display: inline-block;
    }

    .dropdown-content {
        display: none;
        position: absolute;
        background-color: rgba(128, 128, 128, 0.847);
        min-width: 160px;
        box-shadow: 0 8px 16px rgba(0,0,0,0.2);
        z-index: 1;
        padding: 10px 0;
        margin-top: 10px;
    }

    .dropdown:hover .dropdown-content {
        display: block;
    }

    .dropdown-content a {
        color: black;
        padding: 12px 16px;
        display: block;
        text-decoration: none;
    }

        .dropdown-content a:hover {
            background-color: #f1f1f1;
        }
</style>
