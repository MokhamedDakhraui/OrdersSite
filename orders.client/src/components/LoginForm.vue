<script lang="ts" setup>
  import router from '@/router'
  import { useAuthStore } from '@/stores/auth'
  import { useRoute } from 'vuetify/lib/composables/router.mjs'
  import { ref } from 'vue'

  const authStore = useAuthStore()
  const username = ref('')
  const password = ref('')
  const route = useRoute()

  async function login() {
    try {
      await authStore.login(username.value, password.value)
      router.replace(route.value?.redirectedFrom ?? '/')
    } catch {
      // TODO: Display error.
    }
  }
</script>

<template>
  <v-card>
    <form @submit.prevent="login">
      <v-card-title>
        <span class="headline">Login</span>
      </v-card-title>
      <v-card-text>
        <v-container>
          <v-row>
            <v-col cols="12" sm="12">
              <v-text-field required label="Username" v-model="username"></v-text-field>
            </v-col>
          </v-row>
          <v-row>
            <v-col cols="12" sm="12">
              <v-text-field required
                            type="password"
                            label="Password"
                            v-model="password"></v-text-field>
            </v-col>
          </v-row>
        </v-container>
      </v-card-text>
      <v-card-actions>
        <v-btn color="blue darken-1" text type="submit">Login</v-btn>
      </v-card-actions>
    </form>
  </v-card>
</template>
