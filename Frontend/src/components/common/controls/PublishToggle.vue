<template>
  <button
    :class="[
      'publish-toggle-btn',
      isActive ? 'btn-danger' : 'btn-success',
      { 'opacity-50 cursor-not-allowed': loading }
    ]"
    :disabled="loading"
    @click="handleClick"
  >
    <span v-if="loading" class="spinner-border spinner-border-sm me-2" role="status" aria-hidden="true"></span>
    {{ isActive ? '取消公開' : '公開' }}
  </button>
</template>

<script setup>
const props = defineProps({
  isActive: {
    type: Boolean,
    required: true,
  },
  loading: {
    type: Boolean,
    default: false,
  },
});

const emit = defineEmits(['toggle']);

const handleClick = () => {
  emit('toggle', !props.isActive); // 發送事件，帶上新的 isActive 狀態
};
</script>

<style scoped>
/* Tailwind CSS classes are used directly in template for basic styling */
/* You might want to define custom utility classes or extend Tailwind config for specific button styles */

.publish-toggle-btn {
  @apply px-4 py-2 rounded-md font-semibold text-white transition-colors duration-200 ease-in-out;
}

.btn-success {
  @apply bg-green-500 hover:bg-green-600;
}

.btn-danger {
  @apply bg-red-500 hover:bg-red-600;
}

.spinner-border {
  display: inline-block;
  width: 1rem;
  height: 1rem;
  vertical-align: -0.125em;
  border: 0.125em solid currentColor;
  border-right-color: transparent;
  border-radius: 50%;
  -webkit-animation: .75s linear infinite spinner-border;
  animation: .75s linear infinite spinner-border;
}

@keyframes spinner-border {
  to { transform: rotate(360deg); }
}
</style>