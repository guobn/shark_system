<template>
  <AppShell>
    <view class="page process-page">
      <view class="business-card business-card--toolbar">
        <view class="toolbar-title">
          <view class="toolbar-title__main">完成生产</view>
          <view class="toolbar-title__sub">填写加工、质检和入库信息后提交，完成该生产批次的生产流程。</view>
        </view>
      </view>

      <view class="business-card business-card--form">
        <view class="business-form">
          <view class="form-row">
            <view class="form-label">生产批次</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ detail.productionBatchNumber || '-' }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">商品名称</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ detail.productName || '-' }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">开始生产日期</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ formatDate(detail.productionDate) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">加工流程</view>
            <view class="form-field">
              <input v-model="form.processFlow" class="form-input" placeholder="请输入加工流程" />
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">设备信息</view>
            <view class="form-field">
              <input v-model="form.equipmentInfo" class="form-input" placeholder="请输入设备信息" />
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">生产环境</view>
            <view class="form-field">
              <input v-model="form.productionEnvironment" class="form-input" placeholder="请输入生产环境" />
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">保质期</view>
            <view class="form-field">
              <input v-model="form.shelfLife" class="form-input" placeholder="请输入保质期" />
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">加工日期</view>
            <view class="form-field">
              <input v-model="form.processTime" class="form-input" placeholder="YYYY-MM-DDTHH:mm:ss" />
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">操作人员</view>
            <view class="form-field">
              <input v-model="form.operatorName" class="form-input" placeholder="请输入操作人员" />
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">质检报告</view>
            <view class="form-field">
              <input
                v-model="form.qualityInspectionReport"
                class="form-input"
                placeholder="请输入质检报告摘要"
              />
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">实际入库数量</view>
            <view class="form-field">
              <input
                v-model="form.actualInboundQuantity"
                class="form-input"
                type="digit"
                placeholder="请输入实际入库数量"
              />
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">产品入库日期</view>
            <view class="form-field">
              <input v-model="form.inboundTime" class="form-input" placeholder="YYYY-MM-DDTHH:mm:ss" />
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">产品状态</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">待核验</view>
            </view>
          </view>
        </view>

        <view class="form-actions">
          <button class="action-btn action-btn--ghost" @click="goBack">返回生产批次</button>
          <button class="action-btn action-btn--primary" @click="submitProcessInfo">确认完成</button>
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
  productionBatchNumber: '',
  productName: '',
  productionDate: ''
})

const form = reactive({
  processFlow: '',
  equipmentInfo: '',
  productionEnvironment: '',
  shelfLife: '',
  processTime: '',
  operatorName: '',
  qualityInspectionReport: '',
  actualInboundQuantity: '',
  inboundTime: ''
})

onLoad((options) => {
  detail.id = options.id || ''
  detail.productionBatchNumber = decodeURIComponent(options.productionBatchNumber || '')
  detail.productName = decodeURIComponent(options.productName || '')
  detail.productionDate = decodeURIComponent(options.productionDate || '')
})

async function submitProcessInfo() {
  if (
    !detail.id ||
    !form.processFlow.trim() ||
    !form.equipmentInfo.trim() ||
    !form.productionEnvironment.trim() ||
    !form.shelfLife.trim() ||
    !form.processTime.trim() ||
    !form.operatorName.trim() ||
    !form.qualityInspectionReport.trim() ||
    !form.actualInboundQuantity ||
    !form.inboundTime.trim()
  ) {
    uni.showToast({ title: '请填写完整的生产完成信息', icon: 'none' })
    return
  }

  if (isInboundTimeBeforeProductionDate(form.inboundTime, detail.productionDate)) {
    uni.showToast({ title: '产品入库日期不能早于开始生产日期', icon: 'none' })
    return
  }

  if (isProcessTimeBeforeProductionDate(form.processTime, detail.productionDate)) {
    uni.showToast({ title: '加工日期不能早于开始生产日期', icon: 'none' })
    return
  }

  if (isProcessTimeAfterInboundTime(form.processTime, form.inboundTime)) {
    uni.showToast({ title: '加工日期不能晚于产品入库日期', icon: 'none' })
    return
  }

  try {
    await request({
      url: `/production/batches/${detail.id}/process-info`,
      method: 'POST',
      data: {
        processFlow: form.processFlow.trim(),
        equipmentInfo: form.equipmentInfo.trim(),
        productionEnvironment: form.productionEnvironment.trim(),
        shelfLife: form.shelfLife.trim(),
        processTime: form.processTime.trim(),
        operatorName: form.operatorName.trim(),
        qualityInspectionReport: form.qualityInspectionReport.trim(),
        actualInboundQuantity: Number(form.actualInboundQuantity),
        inboundTime: form.inboundTime.trim()
      }
    })

    uni.showToast({ title: '生产完成信息已提交', icon: 'success' })
    setTimeout(() => {
      uni.redirectTo({ url: '/pages/production/batches' })
    }, 600)
  } catch (error) {
    uni.showToast({ title: error?.message || '提交失败', icon: 'none' })
  }
}

function goBack() {
  uni.redirectTo({ url: '/pages/production/batches' })
}

function formatDate(value) {
  return value ? String(value).slice(0, 10) : '-'
}

function isInboundTimeBeforeProductionDate(inboundTime, productionDate) {
  const inboundTimestamp = toTimestamp(inboundTime)
  const productionTimestamp = toTimestamp(productionDate)

  if (inboundTimestamp === null || productionTimestamp === null) {
    return false
  }

  return inboundTimestamp < productionTimestamp
}

function isProcessTimeBeforeProductionDate(processTime, productionDate) {
  const processTimestamp = toTimestamp(processTime)
  const productionTimestamp = toTimestamp(productionDate)

  if (processTimestamp === null || productionTimestamp === null) {
    return false
  }

  return processTimestamp < productionTimestamp
}

function isProcessTimeAfterInboundTime(processTime, inboundTime) {
  const processTimestamp = toTimestamp(processTime)
  const inboundTimestamp = toTimestamp(inboundTime)

  if (processTimestamp === null || inboundTimestamp === null) {
    return false
  }

  return processTimestamp > inboundTimestamp
}

function toTimestamp(value) {
  const text = String(value || '').trim()
  if (!text) {
    return null
  }

  const normalized = text.includes('T') ? text : `${text}T00:00:00`
  const timestamp = new Date(normalized).getTime()
  return Number.isNaN(timestamp) ? null : timestamp
}
</script>

<style lang="scss">
.process-page {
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
  display: flex;
  flex-direction: column;
  gap: 24rpx;
}

.form-row {
  display: flex;
  align-items: center;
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
