<template>
  <div class="controls">
    <button @click="$emit('refresh')" :disabled="loading" class="btn-refresh">
      {{ loading ? 'Loading...' : 'Refresh' }}
    </button>
    <div class="pagination">
      <button @click="$emit('previous')" :disabled="currentPage === 1" class="btn-nav">Previous</button>
      <span class="page-info">Page {{ currentPage }}</span>
      <button @click="$emit('next')" class="btn-nav">Next</button>
    </div>
  </div>
</template>

<script setup lang="ts">
defineProps<{
  loading: boolean
  currentPage: number
}>()

defineEmits<{
  refresh: []
  previous: []
  next: []
}>()
</script>

<style scoped>
.controls {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
  gap: 20px;
  margin-top: 20px;
}

button {
  padding: 8px 16px;
  background-color: #4a90e2;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 14px;
  transition: background-color 0.2s ease;
}

button:hover:not(:disabled) {
  background-color: #357abd;
}

button:disabled {
  background-color: #ccc;
  cursor: not-allowed;
}

.pagination {
  display: flex;
  align-items: center;
  gap: 10px;
}

.page-info {
  font-weight: 600;
  min-width: 70px;
  text-align: center;
}
</style>
