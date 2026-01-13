<template>
  <div class="analytics-hub">
    <h1>Analytics</h1>
    <p>Select a section:</p>

    <div class="analytics-links">
      <router-link class="analytics-card" to="/analytics/average">
        <h2>City Average</h2>
        <p>View average transaction amounts per city.</p>
      </router-link>

      <router-link class="analytics-card" to="/analytics/total">
        <h2>State Total</h2>
        <p>View total daily transaction amounts per state.</p>
      </router-link>
    </div>
  </div>
</template>

<script setup lang="ts">
</script>

<style scoped>
.analytics-hub {
  max-width: 800px;
  margin: 0 auto;
  padding: 40px 20px;
  text-align: center;
}

.analytics-links {
  display: flex;
  gap: 20px;
  justify-content: center;
  margin-top: 30px;
  flex-wrap: wrap;
}

.analytics-card {
  display: block;
  background-color: #f4f6f8;
  border: 1px solid #ddd;
  border-radius: 8px;
  padding: 20px;
  width: 220px;
  text-decoration: none;
  color: #333;
  transition: transform 0.2s, box-shadow 0.2s;
}

.analytics-card:hover {
  transform: translateY(-4px);
  box-shadow: 0 6px 15px rgba(0, 0, 0, 0.1);
}

.analytics-card h2 {
  margin: 0 0 10px;
  font-size: 18px;
  color: #4a90e2;
}

.analytics-card p {
  font-size: 14px;
  color: #555;
  margin: 0;
}
</style>