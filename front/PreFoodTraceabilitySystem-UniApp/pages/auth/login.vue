<template>
  <view class="login-page">
    <view class="login-mask">
      <view class="login-panel">
        <view class="login-left">
          <view class="login-avatar-wrap">
            <image class="login-avatar" src="/static/loginbackground.png" mode="aspectFill" />
          </view>
          <view class="login-welcome">Welcome</view>
          <view class="login-system-name">基于区块链的预制菜溯源系统</view>
          <view class="login-slogan">构建预制菜全流程可信追踪与信息协同平台</view>
        </view>

        <view class="login-right">
          <view class="login-title">用户登录</view>
          <view class="login-subtitle">请选择角色并输入账号密码进入系统</view>

          <view class="login-form-item">
            <view class="login-form-label">账号：</view>
            <input
              v-model="form.account"
              class="login-input"
              placeholder="请输入账号"
              placeholder-class="login-placeholder"
            />
          </view>

          <view class="login-form-item">
            <view class="login-form-label">密码：</view>
            <input
              v-model="form.password"
              class="login-input"
              password
              placeholder="请输入密码"
              placeholder-class="login-placeholder"
            />
          </view>

          <view class="login-form-item">
            <view class="login-form-label">角色：</view>
            <picker :range="roleOptions" :value="roleIndex" range-key="label" @change="onRoleChange">
              <view class="login-picker-value">
                {{ roleOptions[roleIndex].label }}
              </view>
            </picker>
          </view>

          <button class="login-submit" @click="handleLogin">立即登录</button>

          <view class="login-links">
            <text class="login-link" @click="goRegister(2)">注册消费者</text>
            <text class="login-link" @click="goRegister(3)">注册原料商</text>
            <text class="login-link" @click="goRegister(4)">注册生产商</text>
            <text class="login-link" @click="goRegister(5)">注册物流商</text>
            <text class="login-link" @click="goRegister(6)">注册销售商</text>
          </view>
        </view>
      </view>
    </view>
  </view>
</template>

<script setup>
import { reactive, ref } from 'vue'
import { request } from '@/utils/request'
import { roleHomeMap } from '@/utils/navigation'

const roleOptions = [
  { label: '管理员', value: 1 },
  { label: '消费者', value: 2 },
  { label: '原料商', value: 3 },
  { label: '生产商', value: 4 },
  { label: '物流商', value: 5 },
  { label: '销售商', value: 6 }
]

const roleIndex = ref(1)
const form = reactive({
  account: '',
  password: ''
})

function onRoleChange(event) {
  roleIndex.value = Number(event.detail.value)
}

async function handleLogin() {
  if (!form.account || !form.password) {
    uni.showToast({ title: '请填写完整登录信息', icon: 'none' })
    return
  }

  try {
    const result = await request({
      url: '/auth/login',
      method: 'POST',
      data: {
        account: form.account,
        password: form.password,
        role: roleOptions[roleIndex.value].value
      }
    })

    uni.setStorageSync('token', result.token)
    uni.setStorageSync('currentUser', result)

    const targetUrl = roleHomeMap[result.role] || '/pages/dashboard/index'
    uni.reLaunch({ url: targetUrl })
  } catch (error) {
    uni.showToast({ title: error?.message || '登录失败', icon: 'none' })
  }
}

function goRegister(role) {
  uni.navigateTo({ url: `/pages/auth/register?role=${role}` })
}
</script>

<style lang="scss">
.login-page {
  min-height: 100vh;
  background:
    linear-gradient(rgba(14, 24, 48, 0.38), rgba(14, 24, 48, 0.38)),
    url('/static/loginbackground.png') center center / cover no-repeat;
}

.login-mask {
  min-height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 40rpx;
  box-sizing: border-box;
}

.login-panel {
  width: 1220rpx;
  min-height: 610rpx;
  display: flex;
  background: rgba(17, 24, 39, 0.54);
  border: 2rpx solid rgba(255, 255, 255, 0.12);
  box-shadow: 0 24rpx 80rpx rgba(0, 0, 0, 0.34);
  backdrop-filter: blur(6px);
}

.login-left {
  width: 340rpx;
  padding: 110rpx 40rpx 60rpx;
  box-sizing: border-box;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  color: #fff;
  background: rgba(0, 0, 0, 0.18);
}

.login-avatar-wrap {
  width: 196rpx;
  height: 196rpx;
  padding: 8rpx;
  border-radius: 50%;
  background: rgba(255, 255, 255, 0.96);
  box-sizing: border-box;
}

.login-avatar {
  width: 100%;
  height: 100%;
  border-radius: 50%;
}

.login-welcome {
  margin-top: 34rpx;
  font-size: 70rpx;
  line-height: 1;
  color: #ffffff;
}

.login-system-name {
  margin-top: 18rpx;
  text-align: center;
  font-size: 24rpx;
  line-height: 1.8;
  color: rgba(255, 255, 255, 0.9);
}

.login-slogan {
  margin-top: 18rpx;
  text-align: center;
  font-size: 22rpx;
  line-height: 1.8;
  color: rgba(255, 255, 255, 0.72);
}

.login-right {
  flex: 1;
  padding: 72rpx 68rpx 52rpx;
  box-sizing: border-box;
}

.login-title {
  text-align: center;
  color: #ffffff;
  font-size: 46rpx;
  font-weight: 700;
  letter-spacing: 2rpx;
}

.login-subtitle {
  margin: 16rpx 0 52rpx;
  text-align: center;
  color: rgba(255, 255, 255, 0.74);
  font-size: 24rpx;
}

.login-form-item {
  height: 86rpx;
  margin-bottom: 30rpx;
  display: flex;
  align-items: center;
  background: rgba(12, 17, 32, 0.7);
  border: 2rpx solid rgba(255, 255, 255, 0.06);
}

.login-form-label {
  width: 130rpx;
  text-align: center;
  color: #ffffff;
  font-size: 30rpx;
  font-weight: 700;
}

.login-input,
.login-picker-value {
  flex: 1;
  height: 86rpx;
  display: flex;
  align-items: center;
  color: #ffffff;
  font-size: 28rpx;
  padding-right: 24rpx;
  box-sizing: border-box;
}

.login-placeholder {
  color: rgba(255, 255, 255, 0.44);
}

.login-submit {
  height: 92rpx;
  margin-top: 18rpx;
  background: #ff6c2f;
  color: #fff;
  border-radius: 0;
  font-size: 34rpx;
  font-weight: 700;
  line-height: 92rpx;
}

.login-links {
  margin-top: 30rpx;
  display: flex;
  flex-wrap: nowrap;
  align-items: center;
  justify-content: space-between;
  gap: 12rpx;
}

.login-link {
  color: #ffffff;
  font-size: 23rpx;
  white-space: nowrap;
}

@media screen and (max-width: 960px) {
  .login-panel {
    width: 100%;
    min-height: 0;
    flex-direction: column;
  }

  .login-left,
  .login-right {
    width: 100%;
  }

  .login-left {
    padding: 56rpx 36rpx 30rpx;
  }

  .login-right {
    padding: 30rpx 32rpx 40rpx;
  }

  .login-title {
    font-size: 38rpx;
  }

  .login-subtitle {
    margin-bottom: 36rpx;
  }

  .login-welcome {
    font-size: 58rpx;
  }

  .login-form-label {
    width: 120rpx;
    font-size: 28rpx;
  }

  .login-link {
    font-size: 24rpx;
  }

  .login-links {
    flex-wrap: wrap;
    justify-content: center;
    gap: 18rpx;
  }
}
</style>
