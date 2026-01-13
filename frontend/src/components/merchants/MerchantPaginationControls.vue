<template>
  <div class="controls">
    <button @click="$emit('refresh')" :disabled="loading" class="btn-refresh">
      {{ loading ? 'Loading...' : 'Refresh' }}
    </button>
    <div class="pagination">
      <!-- Limit input -->
      <div class="limit-container">
        <label for="limit-input">Limit:</label>
        <input
          id="limit-input"
          type="number"
          min="1"
          :value="pageSizeLocal"
          @input="onInput($event)"
          @keydown.enter="applyLimit"
          @blur="applyLimit"
          class="limit-input"
        />
      </div>

      <button @click="$emit('previous')" :disabled="currentPage === 1" class="btn-nav">Previous</button>
      <span class="page-info">Page {{ currentPage }}</span>
      <button @click="$emit('next')" :disabled="loading || noMoreResults" class="btn-nav">Next</button>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, watch } from 'vue';

const props = defineProps<{
  loading: boolean
  currentPage: number
  pageSize: number
  noMoreResults?: boolean
}>()

const emit = defineEmits<{
  (e: 'refresh'): void
  (e: 'previous'): void
  (e: 'next'): void
  (e: 'limitChange', newLimit: number): void
}>()

const pageSizeLocal = ref<number>(props.pageSize)

watch(() => props.pageSize, (newVal) => {
  pageSizeLocal.value = newVal
})

const onInput = (event: Event) => {
  const target = event.target as HTMLInputElement
  pageSizeLocal.value = Number(target.value)
}

const applyLimit = () => {
  if(pageSizeLocal.value > 0) {
    emit('limitChange', pageSizeLocal.value)
  } else {
    pageSizeLocal.value = props.pageSize
  }
}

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

.limit-container {
  display: flex;
  align-items: center;
  gap: 8px;
}

.limit-container label {
  font-size: 14px;
  color: #555;
}

.limit-input {
  width: 60px;
  padding: 6px 8px;
  border: 1px solid #ccc;
  border-radius: 4px;
  font-size: 14px;
}

.page-info {
  color: #555;
  font-size: 14px;
  margin: 0 10px;
}

.btn-nav {
  padding: 8px 12px;
  font-size: 13px;
}

.btn-refresh {
  padding: 8px 16px;
  font-size: 14px;
}
</style>
