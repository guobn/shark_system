<template>
  <AppShell>
    <view class="page create-page">
      <view class="business-card business-card--toolbar">
        <view class="toolbar-title">
          <view class="toolbar-title__main">创建订单</view>
          <view class="toolbar-title__sub">确认商品信息后填写购买数量并提交订单</view>
        </view>
      </view>

      <view class="business-card business-card--form">
        <view class="business-form">
          <view class="form-row">
            <view class="form-label">商品批次</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ form.productionBatchNumber }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">商品名称</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ form.productName }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">商品规格</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ form.productSpecification }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">销售商</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ form.sellerName }}（{{ form.sellerAccount }}）</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">可购买数量</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ form.availableQuantity }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">购买数量</view>
            <view class="form-field">
              <input v-model="form.orderQuantity" class="form-input" type="digit" placeholder="请输入购买数量" />
            </view>
          </view>
        </view>

        <view class="form-actions">
          <button class="action-btn action-btn--primary" @click="submitOrder">提交订单</button>
          <button class="action-btn action-btn--ghost" @click="goBack">返回商品列表</button>
        </view>
      </view>
    </view>
  </AppShell>
</template>

<script setup>
import { onLoad } from '@dcloudio/uni-app'
import { reactive } from 'vue'
import AppShell from '../../components/AppShell.vue'
import { request } from '../../utils/request'

const form = reactive({
  sellerUserId: '',
  sellerProductStockId: '',
  sellerAccount: '',
  sellerName: '',
  productionBatchNumber: '',
  productName: '',
  productSpecification: '',
  availableQuantity: '',
  orderQuantity: ''
})

onLoad((options) => {
  form.sellerUserId = options.sellerUserId || ''
  form.sellerProductStockId = options.id || ''
  form.sellerAccount = decodeURIComponent(options.sellerAccount || '')
  form.sellerName = decodeURIComponent(options.sellerName || '')
  form.productionBatchNumber = decodeURIComponent(options.productionBatchNumber || '')
  form.productName = decodeURIComponent(options.productName || '')
  form.productSpecification = decodeURIComponent(options.productSpecification || '')
  form.availableQuantity = decodeURIComponent(options.quantity || '')
})

async function submitOrder() {
  const quantity = Number(form.orderQuantity)
  if (!form.sellerUserId || !form.sellerProductStockId || !quantity) {
    uni.showToast({ title: '请输入购买数量', icon: 'none' })
    return
  }

  if (quantity > Number(form.availableQuantity)) {
    uni.showToast({ title: '购买数量不能超过库存数量', icon: 'none' })
    return
  }

  try {
    await request({
      url: '/consumerorders',
      method: 'POST',
      data: {
        sellerUserId: form.sellerUserId,
        sellerProductStockId: form.sellerProductStockId,
        quantity
      }
    })
    uni.showToast({ title: '下单成功', icon: 'success' })
    setTimeout(() => {
      uni.redirectTo({ url: '/pages/consumer/orders' })
    }, 800)
  } catch (error) {
    uni.showToast({ title: error?.message || '下单失败', icon: 'none' })
  }
}

function goBack() {
  uni.redirectTo({ url: '/pages/consumer/products' })
}
</script>

<style lang="scss">
.create-page {
  padding: 12rpx 0 40rpx;
}

.business-card {
  background: #ffffff;
  border-radius: 22rpx;
  box-shadow: 0 10rpx 30rpx rgba(15, 23, 42, 0.06);
}

.business-card + .business-card {
  margin-top: 24rpx;
}

.business-card--toolbar {
  padding: 42rpx 46rpx 36rpx;
}

.toolbar-title__main {
  color: #18181b;
  font-size: 38rpx;
  font-weight: 700;
}

.toolbar-title__sub {
  margin-top: 10rpx;
  color: #71717a;
  font-size: 24rpx;
}

.business-card--form {
  overflow: hidden;
  padding: 40rpx 0 0;
}

.business-form {
  padding: 0 36rpx;
}

.form-row {
  display: flex;
  align-items: center;
  margin-bottom: 36rpx;
}

.form-label {
  width: 180rpx;
  flex-shrink: 0;
  color: #3f3f46;
  font-size: 30rpx;
  font-weight: 600;
  text-align: right;
  padding-right: 26rpx;
  box-sizing: border-box;
}

.form-field {
  flex: 1;
}

.form-input {
  width: 100%;
  min-height: 76rpx;
  padding: 0 24rpx;
  border: 2rpx solid #eceef2;
  background: #ffffff;
  box-sizing: border-box;
  color: #1f2937;
  font-size: 28rpx;
}

.form-input--readonly {
  display: flex;
  align-items: center;
  color: #27272a;
  background: #d4d4d8;
  border-color: #a1a1aa;
}

.form-actions {
  margin-top: 18rpx;
  padding: 0 36rpx 38rpx;
  display: flex;
  justify-content: center;
  gap: 24rpx;
}

.action-btn {
  min-width: 220rpx;
  height: 78rpx;
  line-height: 78rpx;
  border-radius: 10rpx;
  font-size: 30rpx;
  font-weight: 600;
}

.action-btn--primary {
  background: #f97316;
  color: #ffffff;
}

.action-btn--ghost {
  border: 2rpx solid #d4d4d8;
  background: #ffffff;
  color: #52525b;
}

@media screen and (max-width: 960px) {
  .business-card--toolbar {
    padding: 30rpx 24rpx 28rpx;
  }

  .form-row {
    flex-direction: column;
    align-items: stretch;
  }

  .form-label {
    width: 100%;
    text-align: left;
    padding-right: 0;
    margin-bottom: 14rpx;
  }

  .form-actions {
    flex-direction: column;
    gap: 18rpx;
  }

  .action-btn {
    width: 100%;
  }
}
</style>
