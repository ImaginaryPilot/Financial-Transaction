<template>
  <div class="controls">
    <button @click="$emit('refresh')" :disabled="loading" class="btn-refresh">
      {{ loading ? 'Loading...' : 'Refresh' }}
    </button>
    <div class="pagination">
      <!-- Limit input -->
      <div class="limit-container" v-if="props.showLimit !== false">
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
      <button @click="$emit('next')" :disabled="loading || hasMore === false" class="btn-nav">Next</button>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, watch } from 'vue';

const props = defineProps<{
  loading: boolean
  currentPage: number
  pageSize: number
  showLimit? : boolean
  hasMore? : boolean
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

.page-info {
  font-weight: 600;
  min-width: 70px;
  text-align: center;
}
</style>
