<template>
  <div class="active-filters" v-if="activeFilterCount > 0">
    <span class="filter-badge">{{ activeFilterCount }} filter{{ activeFilterCount !== 1 ? 's' : '' }} active</span>
    <div class="filter-tags">
      <slot></slot>
    </div>
  </div>
</template>

<script setup lang="ts">
defineProps<{
  activeFilterCount: number
}>()
</script>

<style scoped>
.active-filters {
  margin-top: 20px;
  padding-top: 15px;
  border-top: 1px solid #ddd;
}

.filter-badge {
  display: inline-block;
  background-color: #4a90e2;
  color: white;
  padding: 4px 10px;
  border-radius: 4px;
  font-size: 12px;
  font-weight: 600;
  margin-bottom: 10px;
}

.filter-tags {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
}
</style>
