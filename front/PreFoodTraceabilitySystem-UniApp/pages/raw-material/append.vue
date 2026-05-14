<template>
  <AppShell>
    <view class="page append-page">
      <view v-if="detail.id" class="append-card">
        <view class="append-form">
          <view class="form-row">
            <view class="form-label">当前批次</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ detail.batchNumber || '' }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">原料名称</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ detail.name || '' }}</view>
            </view>
          </view>

          <template v-if="detail.status === 1">
            <view class="form-row">
              <view class="form-label form-label--required">农残检测报告</view>
              <view class="form-field">
                <input
                  v-model="appendForm.pesticideTestReport"
                  class="form-input"
                  placeholder="请输入农残检测报告摘要"
                />
              </view>
            </view>

            <view class="form-row">
              <view class="form-label form-label--required">存储条件</view>
              <view class="form-field">
                <input
                  v-model="appendForm.storageCondition"
                  class="form-input"
                  placeholder="请输入存储条件"
                />
              </view>
            </view>

            <view class="form-row">
              <view class="form-label form-label--required">保质期</view>
              <view class="form-field">
                <input
                  v-model="appendForm.shelfLife"
                  class="form-input"
                  placeholder="请输入保质期"
                />
              </view>
            </view>

            <view class="form-row form-row--textarea">
              <view class="form-label form-label--required">描述</view>
              <view class="form-field">
                <textarea
                  v-model="appendForm.description"
                  class="form-textarea"
                  placeholder="请输入补充说明"
                />
              </view>
            </view>
          </template>

          <view v-else class="append-locked">
            该原料当前状态为“{{ getRawMaterialStatusText(detail.status) }}”，不可继续追加信息。
          </view>

          <view class="append-actions">
            <button
              class="action-btn action-btn--primary"
              :disabled="detail.status !== 1"
              @click="handleAppend"
            >
              提交追加信息
            </button>
            <button class="action-btn action-btn--ghost" @click="goList">返回列表</button>
          </view>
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
import { getRawMaterialStatusText } from '../../utils/rawMaterial'

const detail = reactive({})
const appendForm = reactive({
  pesticideTestReport: '',
  storageCondition: '',
  shelfLife: '',
  description: ''
})

let rawMaterialId = ''

onLoad((options) => {
  rawMaterialId = options.id || ''
  loadDetail()
})

async function loadDetail() {
  if (!rawMaterialId) return
  try {
    const result = await request({ url: `/rawmaterials/${rawMaterialId}` })
    Object.keys(detail).forEach((key) => delete detail[key])
    Object.assign(detail, result)
    appendForm.pesticideTestReport = result.pesticideTestReport || ''
    appendForm.storageCondition = result.storageCondition || ''
    appendForm.shelfLife = result.shelfLife || ''
    appendForm.description = result.description || ''
  } catch (error) {
    uni.showToast({ title: error?.message || '加载详情失败', icon: 'none' })
  }
}

async function handleAppend() {
  if (detail.status !== 1) {
    uni.showToast({ title: '当前状态不可追加信息', icon: 'none' })
    return
  }

  const payload = {
    pesticideTestReport: appendForm.pesticideTestReport.trim(),
    storageCondition: appendForm.storageCondition.trim(),
    shelfLife: appendForm.shelfLife.trim(),
    description: appendForm.description.trim()
  }

  if (
    !payload.pesticideTestReport ||
    !payload.storageCondition ||
    !payload.shelfLife ||
    !payload.description
  ) {
    uni.showToast({ title: '请填写完整追加信息', icon: 'none' })
    return
  }

  try {
    await request({
      url: `/rawmaterials/${rawMaterialId}/append-info`,
      method: 'POST',
      data: payload
    })
    uni.showToast({ title: '追加成功', icon: 'success' })
    setTimeout(() => {
      goList()
    }, 800)
  } catch (error) {
    uni.showToast({ title: error?.message || '追加失败', icon: 'none' })
  }
}

function goList() {
  uni.redirectTo({ url: '/pages/raw-material/list' })
}
</script>

<style lang="scss">
.append-page {
  padding: 12rpx 0 40rpx;
}

.append-card {
  background: #ffffff;
  border-radius: 22rpx;
  box-shadow: 0 10rpx 30rpx rgba(15, 23, 42, 0.06);
  padding: 56rpx 72rpx 64rpx;
}

.append-form {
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

.form-label--required::before {
  content: '*';
  color: #ef4444;
  margin-right: 8rpx;
}

.form-field {
  flex: 1;
  min-width: 0;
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
  min-height: 240rpx;
  padding: 22rpx 24rpx;
  border: 2rpx solid #eceef2;
  background: #ffffff;
  box-sizing: border-box;
  color: #1f2937;
  font-size: 28rpx;
}

.append-locked {
  margin-top: 12rpx;
  padding: 28rpx 32rpx;
  border-radius: 16rpx;
  background: #fff7ed;
  color: #c2410c;
  font-size: 28rpx;
}

.append-actions {
  margin-top: 58rpx;
  display: flex;
  justify-content: center;
  gap: 28rpx;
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
  .append-card {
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

  .append-actions {
    flex-direction: column;
    gap: 18rpx;
  }

  .action-btn {
    width: 100%;
  }
}
</style>
