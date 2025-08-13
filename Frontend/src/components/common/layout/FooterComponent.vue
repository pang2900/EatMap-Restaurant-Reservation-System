<script setup>

</script>

<template>
  <footer class="footer-bar container-fluid">
    <div class="footer-left mb-4 col-8 row">
      <img class="col-sm-4 col-12 p-0 ms-2" src="@/images/EatMap-NoBG.png" alt="EatMap Logo" />
      <span class="footer-copyright col-sm-8 col-12">
        © 2025 EatMap 美食地圖<br>
      </span>
    </div>
    <div class="col-4 mb-4">
      <div class="footer-right justify-content-end">
        <a href="#" class="footer-icon" aria-label="Instagram"><i class="bi bi-instagram"></i></a>
        <a href="#" class="footer-icon" aria-label="Facebook"><i class="bi bi-facebook"></i></a>
        <a href="#" class="footer-icon" aria-label="Github"><i class="bi bi-github"></i></a>
      </div>
    </div>
    <div class="col-lg-8 col-12">
      <div class="footer-bottom">
        <span class="footer-copyright">
          本專題「EatMap 美食地圖探索平台」所呈現之商家資料（包含名稱、地址、分類等）源自公開資訊，<br>僅作教育用途及作品集展示，並無商業行為或營利目的。<br>
          所有商家圖片皆為 AI 模擬生成，非商家本人或平台提供之實拍素材，僅為視覺輔助示意。<br>
          如使用到真實商家名稱與位置，皆為資料模擬呈現，敬請見諒。
        </span>
      </div>
    </div>
  </footer>
</template>

<style scoped>
.footer-bar {
  width: 100%;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  border-top: 1px solid rgba(255, 255, 255, 0.1);
  box-shadow:
    0 -4px 16px rgba(0, 0, 0, 0.08),
    0 -1px 4px rgba(0, 0, 0, 0.04);
  padding: 1.5rem 2rem;
  margin: 0 auto;
  display: flex;
  justify-content: space-between;
  align-items: center;
  flex-wrap: wrap;
  position: relative;
  overflow: hidden;
}

.footer-bar::before {
  content: '';
  position: absolute;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background:
    radial-gradient(circle at 20% 20%, rgba(255, 255, 255, 0.1) 0%, transparent 50%),
    radial-gradient(circle at 80% 80%, rgba(255, 255, 255, 0.05) 0%, transparent 50%);
  pointer-events: none;
}

.footer-left {
  display: flex;
  align-items: center;
  gap: 1rem;
  position: relative;
  z-index: 1;
}

.footer-left img {
  width: 80px;
  height: 80px;
  filter: drop-shadow(0 2px 8px rgba(0, 0, 0, 0.2));
  transition: transform 0.3s ease;
}

.footer-left img:hover {
  transform: scale(1.05);
}

.footer-copyright {
  color: rgba(255, 255, 255, 0.9);
  font-size: 14px;
  font-weight: 500;
  line-height: 1.5;
  text-shadow: 0 1px 2px rgba(0, 0, 0, 0.2);
}

.footer-right {
  display: flex;
  gap: 1rem;
  position: relative;
  z-index: 1;
}

.footer-icon {
  color: rgba(255, 255, 255, 0.8);
  font-size: 20px;
  transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);
  padding: 0.5rem;
  border-radius: 8px;
  background: rgba(255, 255, 255, 0.1);
  backdrop-filter: blur(10px);
  border: 1px solid rgba(255, 255, 255, 0.2);
  display: flex;
  align-items: center;
  justify-content: center;
}

.footer-icon:hover {
  color: #ffffff;
  background: rgba(255, 255, 255, 0.2);
  transform: translateY(-2px);
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
  border-color: rgba(255, 255, 255, 0.3);
}

.footer-bottom {
  width: 100%;
  margin-top: 1rem;
  padding-top: 1rem;
  border-top: 1px solid rgba(255, 255, 255, 0.2);
  position: relative;
  z-index: 1;
}

.footer-bottom .footer-copyright {
  color: rgba(255, 255, 255, 0.7);
  font-size: 12px;
  line-height: 1.6;
  font-weight: 400;
}

@media (max-width: 768px) {
  .footer-bar {
    padding: 1rem 1.5rem;
    align-items: center;
    text-align: center;
  }

  .footer-left {
    flex-direction: column;
    gap: 0.75rem;
    margin-bottom: 1rem;
  }

  .footer-left img {
    width: 60px;
    height: 60px;
  }

  .footer-right {
    justify-content: center;
    margin-bottom: 0.75rem;
    gap: 0.75rem;
  }

  .footer-icon {
    font-size: 18px;
    padding: 0.4rem;
  }

  .footer-bottom {
    margin-top: 0.75rem;
    padding-top: 0.75rem;
  }

  .footer-bottom .footer-copyright {
    font-size: 11px;
  }
}
</style>