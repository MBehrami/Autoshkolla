<template>
    <div class="login-page">
        <div class="login-wrapper">
            <!-- Login Card -->
            <div class="login-card">
                <div class="login-card-header">
                    <v-img @click="switchToLanding" :src="logoSrc" max-width="140" class="cursor-pointer mx-auto mb-5"></v-img>
                    <p class="login-subtitle">Sistemi i menaxhimit</p>
                </div>

                <v-form v-model="signInFormValid" @submit.prevent="submitSignInForm">
                    <div class="login-fields">
                        <div class="field-group">
                            <label class="field-label">Email</label>
                            <v-text-field
                                v-model="signInForm.email"
                                :rules="emailRules"
                                placeholder="emri@email.com"
                                variant="outlined"
                                density="comfortable"
                                prepend-inner-icon="mdi-email-outline"
                                hide-details="auto"
                                required
                                class="login-input"
                            ></v-text-field>
                        </div>

                        <div class="field-group">
                            <label class="field-label">Fjalëkalimi</label>
                            <v-text-field
                                v-model="signInForm.password"
                                :rules="passwordRules"
                                placeholder="Shkruani fjalëkalimin"
                                variant="outlined"
                                density="comfortable"
                                prepend-inner-icon="mdi-lock-outline"
                                :append-inner-icon="showPassword ? 'mdi-eye-off-outline' : 'mdi-eye-outline'"
                                :type="showPassword ? 'text' : 'password'"
                                @click:append-inner="showPassword = !showPassword"
                                hide-details="auto"
                                required
                                class="login-input"
                            ></v-text-field>
                        </div>
                    </div>

                    <div class="login-actions">
                        <v-btn
                            :disabled="!signInFormValid"
                            :loading="loading"
                            block
                            size="large"
                            type="submit"
                            color="#1e293b"
                            class="login-btn"
                        >
                            Hyr
                        </v-btn>
                    </div>
                </v-form>

                <div class="text-center mt-3">
                    <v-btn variant="text" size="small" class="text-none" @click="forgotDialog = true">Keni harruar fjalëkalimin?</v-btn>
                </div>

                <v-dialog v-model="forgotDialog" max-width="400">
                    <v-card title="Rivendos fjalëkalimin">
                        <v-form v-model="forgotValid" @submit.prevent="sendResetLink">
                            <v-card-text>
                                <p class="text-body-2 mb-4">Shkruani email-in tuaj dhe do t'ju dërgojmë një lidhje për të vendosur fjalëkalim të ri.</p>
                                <v-text-field v-model="forgotEmail" :rules="emailRules" label="Email" variant="outlined"
                                    density="comfortable" prepend-inner-icon="mdi-email-outline"></v-text-field>
                            </v-card-text>
                            <v-card-actions>
                                <v-spacer></v-spacer>
                                <v-btn text="Anulo" @click="forgotDialog = false"></v-btn>
                                <v-btn :disabled="!forgotValid" :loading="forgotLoading" text="Dërgo lidhjen" type="submit"
                                    color="#1e293b" variant="flat" class="text-none"></v-btn>
                            </v-card-actions>
                        </v-form>
                    </v-card>
                </v-dialog>

                
            </div>

            <p class="login-copyright">&copy; {{ new Date().getFullYear() }} Autoshkolla Linda</p>
        </div>
    </div>
</template>

<script setup>
import { detect } from 'detect-browser';
import { useRouter } from 'vue-router';
import { useUserStore } from '@/store/UserStore';
import { useSettingStore } from '@/store/SettingStore';
import { ref } from 'vue';
import { storeToRefs } from 'pinia';

const browser=detect()
const userStore=useUserStore()
const {loading}=storeToRefs(userStore)
const settingStore=useSettingStore()
const signInFormValid=ref(false)
const showPassword=ref(false)
const passwordRules = [
    (v) => !!v || 'Fjalëkalimi është i detyrueshëm',
    (v) => (v && v.length >= 6) || 'Fjalëkalimi duhet të ketë më shumë se 6 karaktere',
]
const emailRules = [
    (v) => !!v || 'Email-i është i detyrueshëm',
    (v) => /.+@.+\..+/.test(v) || 'Email-i duhet të jetë i vlefshëm',
]
const router=useRouter()
const signInForm=ref({
    email:'',
    password:''
})
const appInitialData=JSON.parse(localStorage.getItem('allSettings')) || {}

// Forgot password: the API answers the same way whether or not the email exists.
const forgotDialog=ref(false)
const forgotValid=ref(false)
const forgotLoading=ref(false)
const forgotEmail=ref('')
const sendResetLink=async()=>{
    forgotLoading.value=true
    try{
        const {data}=await userStore.forgotPassword(forgotEmail.value)
        settingStore.toggleSnackbar({status:true,msg:data.responseMsg})
        forgotDialog.value=false
    }catch(e){
        settingStore.toggleSnackbar({status:true,msg:e.response?.data?.responseMsg ?? 'Ndodhi një gabim. Provoni përsëri.'})
    }finally{
        forgotLoading.value=false
    }
}

const logoSrc='/linda_logo.png'

const switchToLanding=()=>{
    // landing page removed; stay on sign-in
}

const submitSignInForm=()=>{
    login()
}

const login=()=>{
    userStore.userSignIn(signInForm.value)
    .then(response=>{
        if(response.status==200){
            userStore.getUserIp()
            .then(res=>{
                const objLogHistory={
                    userId:localStorage.getItem('userId'),
                    ip:res.data.ip,
                    browser:browser.name,
                    browserVersion:browser.version,
                    platform:browser.os                            
                }
                userStore.createHistory(objLogHistory)
                .then((res)=>{
                    localStorage.setItem('logCode',res.data.responseMsg)
                })
                userStore.setVisibility(true)
                settingStore.overlayToggle(true)
                router.push({name:'Dashboard'})
            })
        }else if(response.status==202){
            settingStore.toggleSnackbar({status:true,msg:response.data.responseMsg})
        }
    })
    .catch(error=>{
        const msg = error?.response?.data?.responseMsg
          || (error?.message === 'Network Error'
            ? 'Serveri nuk është i arritshëm. Ju lutem kontrolloni lidhjen tuaj.'
            : 'Hyrja dështoi. Ju lutem provoni përsëri.')
        settingStore.toggleSnackbar({ status: true, msg })
    })
}
</script>

<style scoped>
</style>
