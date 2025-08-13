<script setup>
import { RouterLink } from 'vue-router';
import { Swiper, SwiperSlide } from 'swiper/vue';
import { Autoplay, EffectFade } from 'swiper/modules';

// Import Swiper styles
import 'swiper/css';
import 'swiper/css/effect-fade';

const modules = [Autoplay, EffectFade];

// 背景圖片列表 - 你可以之後添加更多圖片
const backgroundImages = [
    '/src/images/01.jpg',
    '/src/images/02.jpg', // 你之後可以添加這些圖片
    '/src/images/03.jpg',
    '/src/images/04.jpg'
];
</script>

<template>
    <section class="hero-section d-flex align-items-center text-white pb-5">
        <!-- Swiper 背景輪播 -->
        <div class="hero-swiper">
            <Swiper :modules="modules" :slides-per-view="1" :autoplay="{
                delay: 4000,
                disableOnInteraction: false,
            }" :effect="'fade'" :fade-effect="{
                crossFade: true
            }" :loop="true" :speed="1000" class="hero-swiper-container">
                <SwiperSlide v-for="(image, index) in backgroundImages" :key="index" class="hero-slide"
                    :style="{ backgroundImage: `url(${image})` }"></SwiperSlide>
            </Swiper>
        </div>

        <!-- 遮罩層 -->
        <div class="hero-overlay"></div>

        <!-- 內容 -->
        <div class="container text-center hero-content">
            <h1 class="display-4 fw-bold">發現你附近的美味</h1>
            <p class="lead fw-bold">用地圖探索餐廳、預約座位、收藏你的口袋名單</p>
            <RouterLink to="/restaurantsMap" class="btn btn-gradient btn-lg mt-3">開始探索</RouterLink>
        </div>
    </section>
</template>

<style lang="css" scoped>
.hero-section {
    position: relative;
    height: 100vh;
    overflow: hidden;
}

.hero-swiper {
    position: absolute;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    z-index: 1;
}

.hero-swiper-container {
    width: 100%;
    height: 100%;
}

.hero-slide {
    width: 100%;
    height: 100%;
    background-size: cover;
    background-position: center;
    background-repeat: no-repeat;
    background-attachment: fixed;
}

.hero-overlay {
    position: absolute;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    background: linear-gradient(rgba(0, 0, 0, 0.5), rgba(0, 0, 0, 0.5));
    z-index: 2;
}

.hero-content {
    position: relative;
    z-index: 3;
}

.btn-gradient {
    background-image: linear-gradient(to right, #667eea, #764ba2);
    color: #fff;
    border: none;
    padding: 0.6rem 1.2rem;
    border-radius: 30px;
    font-weight: bold;
    transition: transform 0.2s ease, box-shadow 0.2s ease;
}

.btn-gradient:hover {
    transform: scale(1.05);
    background-image: linear-gradient(to right, #0c1f75, #8417f1);
    box-shadow:
        0 0 2px #fff,
        0 0 8px #fff,
        0 0 12px #ff0,
        0 0 16px #f0f,
        0 0 20px #0ff;
}

/* 響應式設計 */
@media (max-width: 768px) {
    .hero-slide {
        background-attachment: scroll;
    }
}
</style>