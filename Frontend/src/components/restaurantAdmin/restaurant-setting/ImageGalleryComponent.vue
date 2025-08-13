<script setup>
import { Swiper, SwiperSlide } from 'swiper/vue';
const props = defineProps({
    images: Array
})

import 'swiper/css';

import 'swiper/css/grid';
import 'swiper/css/pagination';

import { Grid, Pagination } from 'swiper/modules';

const modules = [Grid, Pagination];

const emit = defineEmits(['upload'])

function handleUpload() {
    emit('upload')
}

function handleDelete(imageData) {
    emit('delete', imageData)
}
</script>

<template>
    <swiper :slidesPerView="2" :grid="{
        rows: 2,
    }" :spaceBetween="10" :pagination="{
        clickable: true,
    }" :modules="modules" class="mySwiper">
        <swiper-slide v-for="(image, index) in props.images" :key="image.photoId" class="popout">
            <div class="position-relative">
                <!-- 刪除按鈕 -->
                <button @click="handleDelete({ photoId: image.photoId, photoUrl: image.photoUrl })"
                    class="btn btn-sm btn-danger position-absolute top-0 end-0 m-1" style="z-index: 2;">
                    <i class="bi bi-x-lg"></i>
                </button>

                <!-- 圖片 -->
                <img :src="image.photoUrl" class="w-100 object-fit-cover rounded" style="min-height: 120px;"
                    :alt="'餐廳圖片 ' + (index + 1)">
            </div>
        </swiper-slide>
        <button @click="handleUpload" class="btn btn-primary btn-sm position-absolute bottom-0 end-0 m-2"
            style="z-index: 99;">
            <i class="bi bi-plus-lg"></i> 新增圖片
        </button>
    </swiper>
</template>

<style lang="css" scoped>
.swiper {
    width: 100%;
    margin-left: auto;
    margin-right: auto;
    max-height: 250px;
    position: relative;
}

.swiper-slide {
    font-size: 18px;
    display: flex;
    justify-content: center;
}

.popout:hover {
    transform: translateY(-2px);
}

img {
    max-height: 50px;
}
</style>