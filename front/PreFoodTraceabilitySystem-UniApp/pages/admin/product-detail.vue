<template>
  <AppShell>
    <view class="page detail-page">
      <view v-if="detail.id" class="detail-card">
        <view class="detail-form">
          <view class="form-row">
            <view class="form-label">生产批次</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.productionBatchNumber) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">产品名称</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.productName) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">产品规格</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.productSpecification) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">生产商账号</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.producerAccount) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">产品状态</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ getProductStatusText(detail.status) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">生产数量</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.productionQuantity) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">生产日期</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ formatDate(detail.productionDate) }}</view>
            </view>
          </view>

          <view class="form-row form-row--textarea">
            <view class="form-label">原料使用明细</view>
            <view class="form-field">
              <view class="form-textarea form-textarea--readonly">{{ displayText(detail.sourceRawMaterialBatchNumber) }}</view>
            </view>
          </view>

          <view class="form-row form-row--textarea">
            <view class="form-label">加工流程</view>
            <view class="form-field">
              <view class="form-textarea form-textarea--readonly">{{ displayText(detail.processFlow) }}</view>
            </view>
          </view>

          <view class="form-row form-row--textarea">
            <view class="form-label">设备信息</view>
            <view class="form-field">
              <view class="form-textarea form-textarea--readonly">{{ displayText(detail.equipmentInfo) }}</view>
            </view>
          </view>

          <view class="form-row form-row--textarea">
            <view class="form-label">生产环境</view>
            <view class="form-field">
              <view class="form-textarea form-textarea--readonly">{{ displayText(detail.productionEnvironment) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">保质期</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.shelfLife) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">加工时间</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ formatDateTime(detail.processTime) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">操作人员</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.operatorName) }}</view>
            </view>
          </view>

          <view class="form-row form-row--textarea">
            <view class="form-label">质检报告</view>
            <view class="form-field">
              <view class="form-textarea form-textarea--readonly">{{ displayText(detail.qualityInspectionReport) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">实际入库数量</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.actualInboundQuantity) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">入库时间</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ formatDateTime(detail.inboundTime) }}</view>
            </view>
          </view>

          <view class="form-row form-row--textarea">
            <view class="form-label">Data Hash</view>
            <view class="form-field">
              <view class="form-textarea form-textarea--readonly hash-text">{{ displayText(detail.dataHash) }}</view>
            </view>
          </view>

          <view class="form-row form-row--textarea">
            <view class="form-label">Tx Hash</view>
            <view class="form-field">
              <view class="form-textarea form-textarea--readonly hash-text">{{ displayText(detail.txHash) }}</view>
            </view>
          </view>

          <view class="form-row form-row--textarea">
            <view class="form-label">完整性校验</view>
            <view class="form-field">
              <view class="verify-panel">
                <button class="action-btn action-btn--primary verify-btn" :disabled="verifying" @click="verifyIntegrity">
                  {{ verifying ? '校验中...' : '校验' }}
                </button>
                <view v-if="verifyResult" :class="['verify-result', verifyResult.isMatched ? 'verify-result--success' : 'verify-result--danger']">
                  {{ verifyResult.message }}
                </view>
                <view v-if="verifyResult" class="verify-hash-block">
                  <view class="verify-hash-label">当前保存的 DataHash</view>
                  <view class="form-textarea form-textarea--readonly hash-text">{{ displayText(verifyResult.storedDataHash) }}</view>
                </view>
                <view v-if="verifyResult" class="verify-hash-block">
                  <view class="verify-hash-label">重新计算的 DataHash</view>
                  <view class="form-textarea form-textarea--readonly hash-text">{{ displayText(verifyResult.recalculatedDataHash) }}</view>
                </view>
              </view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">最后更新时间</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ formatDateTime(detail.lastUpdateTime) }}</view>
            </view>
          </view>

          <view class="detail-actions">
            <button class="action-btn action-btn--ghost" @click="goBack">返回列表</button>
          </view>
        </view>
      </view>
    </view>
  </AppShell>
</template>

<script setup>
import { reactive, ref } from 'vue'
import { onLoad } from '@dcloudio/uni-app'
import AppShell from '../../components/AppShell.vue'
import { request } from '../../utils/request'
import { getProductStatusText } from '../../utils/product'

const detail = reactive({})
const verifying = ref(false)
const verifyResult = ref(null)
let productId = ''
let fromPage = 'list'

onLoad((options) => {
  productId = options.id || ''
  fromPage = options.from || 'list'
  loadDetail()
})

async function loadDetail() {
  if (!productId) return
  try {
    const result = await request({ url: `/adminproduction/products/${productId}` })
    verifyResult.value = null
    Object.keys(detail).forEach((key) => delete detail[key])
    Object.assign(detail, result)
  } catch (error) {
    uni.showToast({ title: error?.message || '加载详情失败', icon: 'none' })
  }
}

function displayText(value) {
  return value === null || value === undefined || value === '' ? '-' : String(value)
}

function formatDate(value) {
  return value ? String(value).slice(0, 10) : '-'
}

function formatDateTime(value) {
  return value ? String(value).replace('T', ' ').slice(0, 19) : '-'
}

async function verifyIntegrity() {
  if (!productId || verifying.value) {
    return
  }

  verifying.value = true
  try {
    verifyResult.value = await request({ url: `/adminproduction/products/${productId}/integrity` })
    uni.showToast({ title: verifyResult.value.isMatched ? '校验一致' : '校验不一致', icon: 'none' })
  } catch (error) {
    uni.showToast({ title: error?.message || '完整性校验失败', icon: 'none' })
  } finally {
    verifying.value = false
  }
}

function goBack() {
  const target = fromPage === 'audits' ? '/pages/admin/product-audits' : '/pages/admin/product-list'
  uni.redirectTo({ url: target })
}
</script>

<style lang="scss" scoped>
.detail-page {
  padding: 12rpx 0 40rpx;
}

.detail-card {
  background: #ffffff;
  border-radius: 22rpx;
  box-shadow: 0 10rpx 30rpx rgba(15, 23, 42, 0.06);
  padding: 56rpx 72rpx 64rpx;
}

.detail-form {
  max-width: 1040rpx;
  margin: 0 auto;
}

.form-row {
  display: flex;
  align-items: center;
  margin-bottom: 42rpx;
}

.form-row--textarea {
  align-items: flex-start;
}

.form-label {
  width: 180rpx;
  flex-shrink: 0;
  color: #3f3f46;
  font-size: 32rpx;
  font-weight: 600;
  text-align: right;
  padding-right: 26rpx;
  box-sizing: border-box;
}

.form-field {
  flex: 1;
  min-width: 0;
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

.form-textarea--readonly {
  color: #27272a;
  background: #d4d4d8;
  border-color: #a1a1aa;
}

.hash-text {
  min-height: 140rpx;
  word-break: break-all;
}

.verify-panel {
  display: flex;
  flex-direction: column;
  gap: 18rpx;
}

.verify-btn {
  width: 240rpx;
}

.verify-result {
  padding: 18rpx 22rpx;
  border-radius: 12rpx;
  font-size: 26rpx;
  line-height: 1.6;
}

.verify-result--success {
  background: #ecfdf5;
  color: #047857;
  border: 2rpx solid #a7f3d0;
}

.verify-result--danger {
  background: #fff1f2;
  color: #be123c;
  border: 2rpx solid #fecdd3;
}

.verify-hash-block {
  display: flex;
  flex-direction: column;
  gap: 10rpx;
}

.verify-hash-label {
  color: #52525b;
  font-size: 26rpx;
  font-weight: 600;
}

.detail-actions {
  margin-top: 58rpx;
  display: flex;
  justify-content: center;
}

.action-btn {
  min-width: 220rpx;
  height: 78rpx;
  line-height: 78rpx;
  border-radius: 10rpx;
  font-size: 30rpx;
  font-weight: 600;
}

.action-btn--ghost {
  border: 2rpx solid #d4d4d8;
  background: #ffffff;
  color: #52525b;
}

.action-btn--primary {
  border: 2rpx solid #fdba74;
  background: #fff7ed;
  color: #ea580c;
}

@media screen and (max-width: 960px) {
  .detail-card {
    padding: 36rpx 28rpx 44rpx;
  }

  .form-row {
    flex-direction: column;
    align-items: stretch;
    margin-bottom: 28rpx;
  }

  .form-label {
    width: 100%;
    text-align: left;
    padding-right: 0;
    margin-bottom: 14rpx;
    font-size: 28rpx;
  }

  .action-btn {
    width: 100%;
  }
}
</style>
