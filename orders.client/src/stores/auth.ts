import { acceptHMRUpdate, defineStore } from "pinia";

interface User {
  user: null | {
    username: string
    email: string
  }
}

export const useAuthStore = defineStore('auth',
  {
    state: (): User => ({ user: null }),
    getters: {
      isAuthenticated(state) {
        return Boolean(state.user);
      }
    },
    actions: {
      // eslint-disable-next-line @typescript-eslint/no-unused-vars
      async login(username: string, password: string) {
        this.user = {
          username,
          email: username + '-manager@gmail.com'
        };
      },
      async logout() {
        this.user = null;
      }
    }
  }
)

import.meta.hot?.accept(acceptHMRUpdate(useAuthStore, import.meta.hot))
