<template>
  <AppShell>
    <view class="page ship-page">
      <view class="business-card business-card--toolbar">
        <view class="toolbar-title">
          <view class="toolbar-title__main">订单发货</view>
          <view class="toolbar-title__sub">填写物流单号、车辆信息和出厂检验报告后提交发货</view>
        </view>
      </view>

      <view class="business-card business-card--form">
        <view class="business-form">
          <view class="form-row">
            <view class="form-label">订单号</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ detail.orderNumber }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">消费者账号</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ detail.consumerAccount }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">商品批次</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ detail.productionBatchNumber }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">商品名称</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ detail.productName }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">发货数量</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ detail.quantity }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">物流单号</view>
            <view class="form-field">
              <input v-model="form.logisticsNumber" class="form-input" placeholder="请输入物流单号" />
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">车辆信息</view>
            <view class="form-field">
              <input v-model="form.vehicleInfo" class="form-input" placeholder="请输入车辆信息" />
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">司机名称</view>
            <view class="form-field">
              <input v-model="form.driverName" class="form-input" placeholder="请输入司机名称" />
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">联系电话</view>
            <view class="form-field">
              <input v-model="form.contactPhone" class="form-input" placeholder="请输入联系电话" />
            </view>
          </view>

          <view class="form-row form-row--textarea">
            <view class="form-label">附加质检说明</view>
            <view class="form-field">
              <textarea
                v-model="form.factoryInspectionReport"
                class="form-textarea"
                placeholder="可选填写"
              />
            </view>
          </view>
        </view>

        <view class="form-actions">
          <button class="action-btn action-btn--primary" @click="shipOrder">确认发货</button>
          <button class="action-btn action-btn--ghost" @click="goBack">返回消费者订单</button>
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

const detail = reactive({
  id: '',
  orderNumber: '',
  consumerAccount: '',
  productionBatchNumber: '',
  productName: '',
  quantity: ''
})

const form = reactive({
  logisticsNumber: '',
  vehicleInfo: '',
  driverName: '',
  contactPhone: '',
  factoryInspectionReport: ''
})

onLoad((options) => {
  detail.id = options.id || ''
  detail.orderNumber = decodeURIComponent(options.orderNumber || '')
  detail.consumerAccount = decodeURIComponent(options.consumerAccount || '')
  detail.productionBatchNumber = decodeURIComponent(options.productionBatchNumber || '')
  detail.productName = decodeURIComponent(options.productName || '')
  detail.quantity = decodeURIComponent(options.quantity || '')
})

async function shipOrder() {
  if (!form.logisticsNumber.trim() || !form.vehicleInfo.trim() || !form.driverName.trim() || !form.contactPhone.trim()) {
    uni.showToast({ title: '请填写物流单号、车辆信息、司机名称和联系电话', icon: 'none' })
    return
  }

  try {
    await request({
      url: `/sellerconsumerorders/${detail.id}/ship`,
      method: 'POST',
      data: {
        logisticsNumber: form.logisticsNumber.trim(),
        vehicleInfo: form.vehicleInfo.trim(),
        driverName: form.driverName.trim(),
        contactPhone: form.contactPhone.trim(),
        factoryInspectionReport: form.factoryInspectionReport.trim()
      }
    })
    uni.showToast({ title: '发货成功', icon: 'success' })
    setTimeout(() => {
      uni.redirectTo({ url: '/pages/seller/consumer-orders' })
    }, 800)
  } catch (error) {
    uni.showToast({ title: error?.message || '发货失败', icon: 'none' })
  }
}

function goBack() {
  uni.redirectTo({ url: '/pages/seller/consumer-orders' })
}
</script>

<style lang="scss">
.ship-page {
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

.form-row--textarea {
  align-items: flex-start;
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
  height: 76rpx;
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

.form-textarea {
  width: 100%;
  min-height: 180rpx;
  padding: 22rpx 24rpx;
  border: 2rpx solid #eceef2;
  background: #ffffff;
  box-sizing: border-box;
  color: #1f2937;
  font-size: 28rpx;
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
