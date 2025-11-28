<script lang="ts" setup>
  import { courses } from '@/domain/order'
  import { useOrderDetailsStore } from '@/stores/orderDetails'
  import { onMounted } from 'vue'

  const props = defineProps<{ orderId: string }>()

  const orderStore = useOrderDetailsStore()

  function getOrderDetails() {
    return orderStore.load(props.orderId)
  }

  onMounted(getOrderDetails)
</script>

<template>
  <v-row v-if="orderStore.loading" justify="center">
    <v-progress-circular indeterminate></v-progress-circular>
  </v-row>
  <!-- TODO: Reroute to error view instead. -->
  <v-row v-else-if="orderStore.error" justify="center">
    <v-alert justify="center">{{ orderStore.error }}</v-alert>
  </v-row>
  <v-card v-else>
    <v-card-title>
      <span class="headline">Order #{{ orderStore.id }}</span>
    </v-card-title>
    <v-card-text>
      <v-list>
        <v-list-item v-if="orderStore.photo">
          <v-card>
            <v-img max-height="200" :src="orderStore.photoDownloadUrl"></v-img>
          </v-card>
        </v-list-item>
        <v-list-item>
          <v-list-item-title>Name</v-list-item-title>
          <v-list-item-subtitle>{{ orderStore.name }}</v-list-item-subtitle>
        </v-list-item>
        <v-list-item>
          <v-list-item-title>E-mail</v-list-item-title>
          <v-list-item-subtitle>{{ orderStore.email }}</v-list-item-subtitle>
        </v-list-item>
        <v-list-item>
          <v-list-item-title>Date Of Birth</v-list-item-title>
          <v-list-item-subtitle>{{ orderStore.formattedDateOfBirth }}</v-list-item-subtitle>
        </v-list-item>
        <v-list-item>
          <v-list-item-title>Courses</v-list-item-title>
          <v-list-item-subtitle>
            {{
            orderStore.courses
              ?.map((course) => courses.find((c) => c.id === course)?.title)
              .join(', ')
            }}
          </v-list-item-subtitle>
        </v-list-item>
        <v-list-item>
          <v-list-item-title>Created At</v-list-item-title>
          <v-list-item-subtitle>{{ orderStore.formattedCreatedAt }}</v-list-item-subtitle>
        </v-list-item>
      </v-list>
    </v-card-text>
  </v-card>
</template>
