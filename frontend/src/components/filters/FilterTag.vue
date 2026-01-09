<template>
  <span class="tag">
    {{ label }}
    <button @click="onClear" class="clear-btn">&times;</button>
  </span>
</template>

<script setup lang="ts">
defineProps<{
  label: string
}>()

const emit = defineEmits<{
  clear: []
}>()

const onClear = () => {
  emit('clear')
}
</script>

<style scoped>
.tag {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  background-color: #e8f0ff;
  color: #4a90e2;
  padding: 4px 8px;
  border-radius: 4px;
  font-size: 13px;
}

.clear-btn {
  background: none;
  border: none;
  color: #4a90e2;
  cursor: pointer;
  font-size: 16px;
  padding: 0;
  display: inline-flex;
  align-items: center;
  transition: color 0.2s ease;
}

.clear-btn:hover {
  color: #357abd;
}
</style>
