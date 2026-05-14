<template>
  <scroll-view scroll-y class="register-page">
    <view class="register-mask">
      <view class="register-panel">
        <view class="register-left">
          <view class="register-avatar-wrap">
            <image class="register-avatar" src="/static/registerbackground.png" mode="aspectFill" />
          </view>
          <view class="register-welcome">Welcome</view>
          <view class="register-system-name">基于区块链的预制菜溯源系统</view>
          <view class="register-slogan">请根据实际身份完成注册，后续将按角色进入对应业务模块</view>
        </view>

        <view class="register-right">
          <view class="register-title">用户注册</view>
          <view class="register-subtitle">保留系统业务字段，统一采用当前风格化界面</view>

          <view class="register-form-item">
            <view class="register-form-label">角色：</view>
            <picker :range="roleOptions" :value="roleIndex" range-key="label" @change="onRoleChange">
              <view class="register-picker-value">{{ roleOptions[roleIndex].label }}</view>
            </picker>
          </view>

          <view class="register-form-item">
            <view class="register-form-label">账号：</view>
            <input
              v-model="form.account"
              class="register-input"
              placeholder="请输入登录账号"
              placeholder-class="register-placeholder"
            />
          </view>

          <view class="register-form-item">
            <view class="register-form-label">密码：</view>
            <input
              v-model="form.password"
              class="register-input"
              password
              placeholder="请输入登录密码"
              placeholder-class="register-placeholder"
            />
          </view>

          <view class="register-form-item">
            <view class="register-form-label">确认密码：</view>
            <input
              v-model="form.confirmPassword"
              class="register-input"
              password
              placeholder="请再次输入密码"
              placeholder-class="register-placeholder"
            />
          </view>

          <view class="register-form-item">
            <view class="register-form-label">{{ isEnterpriseRole ? '主体名称：' : '姓名：' }}</view>
            <input
              v-model="form.name"
              class="register-input"
              :placeholder="isEnterpriseRole ? '请输入企业或主体名称' : '请输入姓名'"
              placeholder-class="register-placeholder"
            />
          </view>

          <view class="register-form-item">
            <view class="register-form-label">性别：</view>
            <input
              v-model="form.gender"
              class="register-input"
              placeholder="消费者可选填"
              placeholder-class="register-placeholder"
            />
          </view>

          <view class="register-form-item">
            <view class="register-form-label">手机号：</view>
            <input
              v-model="form.phoneNumber"
              class="register-input"
              placeholder="请输入手机号"
              placeholder-class="register-placeholder"
            />
          </view>

          <view class="register-form-item">
            <view class="register-form-label">邮箱：</view>
            <input
              v-model="form.email"
              class="register-input"
              placeholder="请输入邮箱"
              placeholder-class="register-placeholder"
            />
          </view>

          <view class="register-form-item">
            <view class="register-form-label">地址：</view>
            <input
              v-model="form.address"
              class="register-input"
              placeholder="请输入联系地址"
              placeholder-class="register-placeholder"
            />
          </view>

          <view v-if="isEnterpriseRole" class="register-form-item">
            <view class="register-form-label">企业名称：</view>
            <input
              v-model="form.companyName"
              class="register-input"
              placeholder="请输入企业名称"
              placeholder-class="register-placeholder"
            />
          </view>

          <view v-if="isEnterpriseRole" class="register-form-item">
            <view class="register-form-label">信用代码：</view>
            <input
              v-model="form.socialCreditCode"
              class="register-input"
              placeholder="请输入统一社会信用代码"
              placeholder-class="register-placeholder"
            />
          </view>

          <view v-if="isEnterpriseRole" class="register-form-item">
            <view class="register-form-label">联系人：</view>
            <input
              v-model="form.contactPerson"
              class="register-input"
              placeholder="请输入联系人姓名"
              placeholder-class="register-placeholder"
            />
          </view>

          <button class="register-submit" @click="handleRegister">立即注册</button>
          <view class="register-login-tip" @click="goLogin">已有账号，返回登录</view>
        </view>
      </view>
    </view>
  </scroll-view>
</template>

<script setup>
import { computed, reactive, ref } from 'vue'
import { onLoad } from '@dcloudio/uni-app'
import { request } from '@/utils/request'

const roleOptions = [
  { label: '消费者', value: 2 },
  { label: '原料商', value: 3 },
  { label: '生产商', value: 4 },
  { label: '物流商', value: 5 },
  { label: '销售商', value: 6 }
]

const roleIndex = ref(0)
const form = reactive({
  account: '',
  password: '',
  confirmPassword: '',
  name: '',
  gender: '',
  email: '',
  phoneNumber: '',
  address: '',
  companyName: '',
  socialCreditCode: '',
  contactPerson: ''
})

const isEnterpriseRole = computed(() => roleOptions[roleIndex.value].value !== 2)

onLoad((options) => {
  const targetRole = Number(options?.role || 0)
  const index = roleOptions.findIndex((item) => item.value === targetRole)
  if (index >= 0) {
    roleIndex.value = index
  }
})

function onRoleChange(event) {
  roleIndex.value = Number(event.detail.value)
}

async function handleRegister() {
  if (!form.account || !form.password || !form.confirmPassword || !form.name) {
    uni.showToast({ title: '请填写必填信息', icon: 'none' })
    return
  }

  if (form.password !== form.confirmPassword) {
    uni.showToast({ title: '两次输入的密码不一致', icon: 'none' })
    return
  }

  try {
    await request({
      url: '/auth/register',
      method: 'POST',
      data: {
        ...form,
        role: roleOptions[roleIndex.value].value
      }
    })

    uni.showToast({ title: '注册成功', icon: 'success' })
    setTimeout(() => {
      uni.navigateBack()
    }, 800)
  } catch (error) {
    uni.showToast({ title: error?.message || '注册失败', icon: 'none' })
  }
}

function goLogin() {
  uni.navigateBack()
}
</script>

<style lang="scss">
.register-page {
  min-height: 100vh;
  background:
    linear-gradient(rgba(15, 18, 28, 0.38), rgba(15, 18, 28, 0.38)),
    url('/static/registerbackground.png') center center / cover no-repeat;
}

.register-mask {
  min-height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 42rpx 40rpx;
  box-sizing: border-box;
}

.register-panel {
  width: 1160rpx;
  min-height: 900rpx;
  display: flex;
  background: rgba(22, 24, 30, 0.5);
  border: 2rpx solid rgba(255, 255, 255, 0.12);
  box-shadow: 0 24rpx 80rpx rgba(0, 0, 0, 0.34);
  backdrop-filter: blur(6px);
}

.register-left {
  width: 320rpx;
  padding: 120rpx 36rpx 50rpx;
  box-sizing: border-box;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  color: #fff;
  background: rgba(0, 0, 0, 0.12);
}

.register-avatar-wrap {
  width: 196rpx;
  height: 196rpx;
  padding: 8rpx;
  border-radius: 50%;
  background: rgba(255, 255, 255, 0.96);
  box-sizing: border-box;
}

.register-avatar {
  width: 100%;
  height: 100%;
  border-radius: 50%;
}

.register-welcome {
  margin-top: 34rpx;
  font-size: 70rpx;
  line-height: 1;
  color: #ffffff;
}

.register-system-name {
  margin-top: 18rpx;
  text-align: center;
  font-size: 24rpx;
  line-height: 1.8;
  color: rgba(255, 255, 255, 0.88);
}

.register-slogan {
  margin-top: 18rpx;
  text-align: center;
  font-size: 22rpx;
  line-height: 1.8;
  color: rgba(255, 255, 255, 0.72);
}

.register-right {
  flex: 1;
  padding: 56rpx 64rpx 48rpx;
  box-sizing: border-box;
}

.register-title {
  text-align: center;
  color: #ffffff;
  font-size: 44rpx;
  font-weight: 700;
  letter-spacing: 2rpx;
}

.register-subtitle {
  margin: 16rpx 0 34rpx;
  text-align: center;
  color: rgba(255, 255, 255, 0.74);
  font-size: 24rpx;
}

.register-form-item {
  height: 82rpx;
  margin-bottom: 24rpx;
  display: flex;
  align-items: center;
  background: rgba(12, 17, 32, 0.68);
  border: 2rpx solid rgba(255, 255, 255, 0.06);
}

.register-form-label {
  width: 170rpx;
  text-align: center;
  color: #ffffff;
  font-size: 28rpx;
  font-weight: 700;
}

.register-input,
.register-picker-value {
  flex: 1;
  height: 82rpx;
  display: flex;
  align-items: center;
  color: #ffffff;
  font-size: 27rpx;
  padding-right: 24rpx;
  box-sizing: border-box;
}

.register-placeholder {
  color: rgba(255, 255, 255, 0.44);
}

.register-submit {
  height: 92rpx;
  margin-top: 28rpx;
  background: #ff6c2f;
  color: #fff;
  border-radius: 0;
  font-size: 34rpx;
  font-weight: 700;
  line-height: 92rpx;
}

.register-login-tip {
  margin-top: 24rpx;
  text-align: center;
  color: #ffffff;
  font-size: 26rpx;
}

@media screen and (max-width: 960px) {
  .register-panel {
    width: 100%;
    min-height: 0;
    flex-direction: column;
  }

  .register-left,
  .register-right {
    width: 100%;
  }

  .register-left {
    padding: 52rpx 30rpx 24rpx;
  }

  .register-right {
    padding: 30rpx 28rpx 38rpx;
  }

  .register-title {
    font-size: 36rpx;
  }

  .register-subtitle {
    margin-bottom: 28rpx;
  }

  .register-welcome {
    font-size: 58rpx;
  }

  .register-form-label {
    width: 150rpx;
    font-size: 26rpx;
  }
}
</style>
