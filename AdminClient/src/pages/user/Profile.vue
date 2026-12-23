<template>
    <v-container>
        <div class="mb-6">
            <div class="text-h5 font-weight-bold text-grey-darken-3">Profili juaj</div>
        </div>
        <v-form v-model="valid" @submit.prevent="updateProfile">
            <v-row>
                <v-col cols="12" md="6">
                    <v-text-field v-model="profileForm.fullName" :rules="nameRules" label="Emri" variant="outlined"
                        prepend-inner-icon="mdi-account" clearable required>
                    </v-text-field>
                </v-col>
                <v-col cols="12" md="6">
                    <v-text-field v-model="profileForm.email" :rules="emailRules" label="Email" variant="outlined"
                        prepend-inner-icon="mdi-email" readonly required>
                    </v-text-field>
                </v-col>
            </v-row>
            <v-row>
                <v-col cols="12" md="6">
                    <v-text-field v-model="profileForm.mobile" label="Telefoni" variant="outlined"
                        prepend-inner-icon="mdi-cellphone" clearable>
                    </v-text-field>
                </v-col>
                <v-col cols="12" md="6">
                    <DateInput v-model="profileForm.dateOfBirth" label="Data e Lindjes"
                        api-format="iso" />
                </v-col>
            </v-row>
            <v-row>
                <v-col cols="12">
                    <v-file-upload ref="photoUpload" v-model="photo" :rules="photoRules" :accept="photoTypes.join()"
                        :disabled="loading" hide-details="auto">
                        <div class="d-flex align-center ga-4">
                            <v-avatar size="96" color="grey-lighten-2">
                                <v-img v-if="photoPreview || imagePreviewSrc" :src="photoPreview || imagePreviewSrc" cover></v-img>
                                <v-icon v-else size="48">mdi-account</v-icon>
                            </v-avatar>
                            <div>
                                <v-btn :disabled="loading" text="Zgjidh foton" variant="outlined" color="primary"
                                    prepend-icon="mdi-camera" @click="photoUpload.controlRef.click()">
                                </v-btn>
                                <div class="text-caption text-medium-emphasis mt-2">
                                    {{ photoPreview ? `${photo.name} – klikoni Ruaj për ta ruajtur` : 'JPG, PNG, GIF ose WEBP, deri në 5MB' }}
                                </div>
                            </div>
                        </div>
                    </v-file-upload>
                </v-col>
            </v-row>
            <v-row>
                <v-col cols="12" class="d-flex ga-2">
                    <v-btn :disabled="loading || !isChanged" text="Anulo" variant="outlined" color="primary" class="text-capitalize"
                        @click="cancel">
                    </v-btn>
                    <v-btn :disabled="!valid || !isChanged" :loading="loading" text="Ruaj" type="submit" color="primary"
                        class="text-capitalize">
                    </v-btn>
                </v-col>
            </v-row>
        </v-form>
    </v-container>
</template>

<script setup>
import { useUserStore } from '@/store/UserStore';
import { useSettingStore } from '@/store/SettingStore';
import { storeToRefs } from 'pinia';
import { computed, ref, watch } from 'vue';
import DateInput from '@/components/common/DateInput.vue';

const userStore = useUserStore()
const settingStore = useSettingStore()
const { loading } = storeToRefs(userStore)
const imagePreviewSrc = ref('')
const valid = ref(false)
const photo = ref(null)
const photoPreview = ref('')
const photoUpload = ref(null)
const savedProfile = ref(null)
// Same types and size limit as the Users/Upload endpoint
const photoTypes = ['.jpg', '.jpeg', '.png', '.gif', '.webp']
const photoRules = [
    (v) => !v || photoTypes.some((t) => v.name.toLowerCase().endsWith(t)) || 'Lejohen vetëm foto (.jpg, .png, .gif, .webp)',
    (v) => !v || v.size <= 5 * 1024 * 1024 || 'Fotoja nuk duhet të jetë më e madhe se 5MB',
]
const nameRules = [
    (v) => !!v || 'Emri është i detyrueshëm',
    (v) => (v && v.length >= 3) || 'Emri duhet të jetë më i gjatë se 3 karaktere',
]
const emailRules = [
    (v) => !!v || 'Email është i detyrueshëm',
    (v) => /.+@.+\..+/.test(v) || 'Email duhet të jetë i vlefshëm',
]
const profileForm = ref({
    userId: localStorage.getItem('userId'),
    fullName: '',
    email: '',
    mobile: '',
    dateOfBirth: '',
    imagePath: null,
    lastUpdatedBy: localStorage.getItem('userId'),
})

// A cleared field is null and an empty one is '', so both count as empty
const isChanged = computed(() => !!savedProfile.value && (!!photo.value
    || Object.keys(savedProfile.value).some((k) => (profileForm.value[k] || '') !== (savedProfile.value[k] || ''))))

//initialize profile
userStore.getSingleUser(localStorage.getItem('userId'))
    .then(res => {
        if (res.status == 200) {
            profileForm.value.fullName = res.data.fullName
            profileForm.value.email = res.data.email
            profileForm.value.mobile = res.data.mobile
            profileForm.value.dateOfBirth = res.data.dateOfBirth != null ? res.data.dateOfBirth.substr(0, 10) : ''
            profileForm.value.imagePath = res.data.imagePath
            imagePreviewSrc.value = res.data.imagePath != null ? import.meta.env.VITE_API_URL + res.data.imagePath : ''
            savedProfile.value = { ...profileForm.value }
            userStore.setProfileImage(res.data.imagePath)
        }
    })

watch(photo, (file) => {
    if (photoPreview.value) URL.revokeObjectURL(photoPreview.value)
    photoPreview.value = file && photoRules.every((rule) => rule(file) === true) ? URL.createObjectURL(file) : ''
})

//discard unsaved changes
const cancel = () => {
    if (savedProfile.value) profileForm.value = { ...savedProfile.value }
    photo.value = null
}

//profile update, the photo is uploaded only here
const updateProfile = async () => {
    if (!valid.value || !isChanged.value) return
    try {
        const obj = {
            ...profileForm.value,
            dateOfBirth: profileForm.value.dateOfBirth || null
        }
        if (photo.value) {
            const fd = new FormData()
            fd.append('image', photo.value)
            const res = await userStore.imageUpload(fd)
            if (res.status != 200) {
                settingStore.toggleSnackbar({ status: true, msg: res.data.responseMsg })
                return
            }
            obj.imagePath = '/' + res.data.dbPath
        }
        const response = await userStore.updateProfile(obj)
        settingStore.toggleSnackbar({ status: true, msg: response.data.responseMsg })
        if (response.status == 200) {
            profileForm.value.imagePath = obj.imagePath
            imagePreviewSrc.value = obj.imagePath != null ? import.meta.env.VITE_API_URL + obj.imagePath : ''
            savedProfile.value = { ...profileForm.value }
            photo.value = null
            userStore.setProfileImage(obj.imagePath)
        }
    } catch {
        // shown by the global error handler
    }
}

</script>