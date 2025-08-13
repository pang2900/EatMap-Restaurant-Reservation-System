<template>
    <div class="modal-backdrop" @click.self="$emit('close')">
        <div class="modal-content">
            <header>
                <slot name="header" />
            </header>
            <main>
                <slot name="body" />
            </main>
            <footer>
                <slot name="footer" />
            </footer>
        </div>
    </div>
</template>

<script setup>
</script>

<style scoped>
.modal-backdrop {
    margin-top: 0;
    position: fixed;
    top: 0;
    left: 0;
    width: 100vw;
    height: 100vh;
    background: rgba(0, 0, 0, 0.5);
    z-index: 999;
    display: flex;
    justify-content: center;
    align-items: center;
    padding: 1rem;
    /* ✅ 建議加這行 */
    overflow-y: auto;
    /* ✅ 防止內容溢出 */
}

.modal-content {
    background: white;
    padding: 1rem;
    border-radius: 8px;
    min-width: 300px;
    max-width: 70vh;
}
</style>
