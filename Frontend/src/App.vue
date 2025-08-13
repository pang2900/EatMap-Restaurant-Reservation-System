<script setup>
import FooterComponent from '@/components/common/layout/FooterComponent.vue';
import NavBar from '@/components/common/navigation/NavBar.vue';
import ChopsticksCustomCursor from '@/components/ChopsticksCustomCursor.vue';
</script>
<template>
  <div id="app">
    <NavBar></NavBar>
    <RouterView></RouterView>
    <FooterComponent></FooterComponent>
    <!-- 筷子自定義游標 -->
    <ChopsticksCustomCursor />
  </div>
</template>

<style lang="scss">
// App.vue 現在使用統一的設計系統
// 全局樣式已在 main.js 中導入
#app {
  min-height: 100vh;
  display: flex;
  flex-direction: column;
}

// 確保主要內容區域填滿剩餘空間
.router-view {
  flex: 1;
}
</style>