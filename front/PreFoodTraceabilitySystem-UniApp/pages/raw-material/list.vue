<template>
  <AppShell>
    <view class="page raw-list-page">
      <view class="business-card business-card--toolbar">
        <view class="toolbar-top">
          <view class="toolbar-title">
            <view class="toolbar-title__main">原料台帐信息</view>
            <view class="toolbar-title__sub">查看原料批次基础信息，并可继续追加原料信息或查看详情。</view>
          </view>
        </view>

        <view class="toolbar-panel">
          <view class="toolbar-filter">
            <view class="toolbar-label">原料检索</view>
            <input
              v-model="query.keyword"
              class="toolbar-input"
              placeholder="批次号 / 原料名称 / 品种 / 状态"
            />
          </view>
          <view class="toolbar-actions">
            <button class="toolbar-btn toolbar-btn--primary" @click="applyQuery">查询</button>
            <button class="toolbar-btn toolbar-btn--primary" @click="goCreate">添加</button>
            <button class="toolbar-btn toolbar-btn--ghost" @click="clearQuery">清空</button>
          </view>
        </view>
      </view>

      <view class="business-card business-card--table">
        <view class="section-title">原料批次列表</view>
        <view class="table-panel">
          <view class="table-head raw-table">
            <view>序号</view>
            <view>批次号</view>
            <view class="raw-table__shift-col">原料图片</view>
            <view class="raw-table__shift-col">原料名称</view>
            <view class="raw-table__shift-col">品种</view>
            <view class="raw-table__shift-col">类别</view>
            <view class="raw-table__shift-col">当前数量</view>
            <view class="raw-table__shift-col">入库日期</view>
            <view class="raw-table__shift-col">状态</view>
            <view class="raw-table__ops-head">操作</view>
          </view>

          <view v-if="displayItems.length === 0" class="table-row raw-table">
            <view>-</view>
            <view class="table-cell--strong">暂无数据</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
          </view>

          <view v-for="(item, index) in displayItems" :key="item.id" class="table-row raw-table">
            <view>{{ index + 1 }}</view>
            <view class="table-cell--strong">{{ item.batchNumber }}</view>
            <view class="raw-table__image-cell raw-table__image-col">
              <image
                v-if="resolveImageUrl(item.imageUrl)"
                class="raw-table__image"
                :src="resolveImageUrl(item.imageUrl)"
                mode="aspectFill"
              />
              <view v-else class="raw-table__image-placeholder">暂无图片</view>
            </view>
            <view class="raw-table__shift-col">{{ item.name }}</view>
            <view class="raw-table__shift-col">{{ item.variety }}</view>
            <view class="raw-table__shift-col">{{ item.category }}</view>
            <view class="raw-table__shift-col">{{ item.currentQuantity }}</view>
            <view class="raw-table__shift-col">{{ formatDate(item.inboundDate) }}</view>
            <view class="raw-table__shift-col">{{ getRawMaterialStatusText(item.status) }}</view>
            <view class="table-ops table-ops--double">
              <button
                v-if="canAppend(item)"
                class="table-op-btn table-op-btn--primary"
                @click.stop="goAppend(item.id)"
              >
                原料信息追加
              </button>
              <button class="table-op-btn" @click.stop="goDetail(item.id)">查看</button>
            </view>
          </view>
        </view>
      </view>
    </view>
  </AppShell>
</template>

<script setup>
import { onShow } from '@dcloudio/uni-app'
import { computed, reactive, ref } from 'vue'
import AppShell from '../../components/AppShell.vue'
import { request } from '../../utils/request'
import config from '../../utils/config'
import { getRawMaterialStatusText } from '../../utils/rawMaterial'

const query = reactive({ keyword: '' })
const items = ref([])
const appliedKeyword = ref('')

const displayItems = computed(() => {
  const keyword = appliedKeyword.value.trim().toLowerCase()
  if (!keyword) {
    return items.value
  }

  return items.value.filter((item) =>
    String(item.batchNumber || '').toLowerCase().includes(keyword) ||
    String(item.name || '').toLowerCase().includes(keyword) ||
    String(item.variety || '').toLowerCase().includes(keyword) ||
    String(item.category || '').toLowerCase().includes(keyword) ||
    String(getRawMaterialStatusText(item.status) || '').toLowerCase().includes(keyword))
})

onShow(() => {
  loadData()
})

async function loadData() {
  try {
    items.value = (await request({ url: '/rawmaterials' })) || []
  } catch (error) {
    uni.showToast({ title: error?.message || '加载数据失败', icon: 'none' })
  }
}

function applyQuery() {
  appliedKeyword.value = query.keyword
}

function clearQuery() {
  query.keyword = ''
  appliedKeyword.value = ''
}

function goCreate() {
  uni.navigateTo({ url: '/pages/raw-material/create' })
}

function goDetail(id) {
  uni.navigateTo({ url: `/pages/raw-material/detail?id=${id}` })
}

function goAppend(id) {
  uni.navigateTo({ url: `/pages/raw-material/append?id=${id}` })
}

function canAppend(item) {
  return Number(item.status) === 1
}

function formatDate(value) {
  return value ? String(value).slice(0, 10) : '-'
}

function resolveImageUrl(imageUrl) {
  if (!imageUrl) {
    return ''
  }

  if (/^https?:\/\//i.test(imageUrl)) {
    return imageUrl
  }

  const apiOrigin = config.API_BASE_URL.replace(/\/api\/?$/, '')
  return `${apiOrigin}${imageUrl.startsWith('/') ? imageUrl : `/${imageUrl}`}`
}
</script>

<style lang="scss">
.raw-list-page {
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

.toolbar-panel {
  margin-top: 34rpx;
  display: flex;
  align-items: flex-end;
  justify-content: space-between;
  gap: 24rpx;
}

.toolbar-filter {
  flex: 1;
  min-width: 0;
}

.toolbar-label {
  margin-bottom: 14rpx;
  color: #3f3f46;
  font-size: 28rpx;
  font-weight: 600;
}

.toolbar-input {
  width: 100%;
  height: 76rpx;
  padding: 0 24rpx;
  border: 2rpx solid #eceef2;
  background: #ffffff;
  box-sizing: border-box;
  color: #1f2937;
  font-size: 28rpx;
}

.toolbar-actions {
  display: flex;
  align-items: center;
  gap: 16rpx;
  flex-wrap: wrap;
}

.toolbar-btn {
  min-width: 148rpx;
  height: 76rpx;
  line-height: 76rpx;
  padding: 0 24rpx;
  border-radius: 10rpx;
  font-size: 28rpx;
  font-weight: 600;
}

.toolbar-btn--primary {
  background: #f97316;
  color: #ffffff;
}

.toolbar-btn--ghost {
  border: 2rpx solid #d4d4d8;
  background: #ffffff;
  color: #52525b;
}

.business-card--table {
  overflow: hidden;
  padding: 34rpx 0 0;
}

.section-title {
  padding: 0 36rpx 26rpx;
  color: #18181b;
  font-size: 32rpx;
  font-weight: 700;
}

.table-panel {
  background: transparent;
  box-shadow: none;
  border-radius: 0;
}

.raw-table {
  grid-template-columns: 0.6fr 1.4fr 1fr 1fr 0.9fr 0.9fr 0.9fr 1fr 0.9fr 1.8fr;
}

.table-head,
.table-row {
  padding-left: 26rpx;
  padding-right: 26rpx;
}

.table-head {
  background: #fcfcfd;
}

.table-row {
  min-height: 100rpx;
}

.table-ops--double {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 10rpx;
  flex-wrap: nowrap;
  width: fit-content;
  justify-self: center;
}

.table-op-btn {
  min-width: 108rpx;
  height: 58rpx;
  line-height: 58rpx;
  padding: 0 16rpx;
  border-radius: 12rpx;
  font-size: 24rpx;
  text-align: center;
  margin: 0;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  flex: 0 0 auto;
}

.table-op-btn--primary {
  border-color: #fb923c;
  color: #ea580c;
  background: #fff7ed;
}

.raw-table__ops-head {
  justify-self: center;
}

.raw-table__shift-col {
  padding-left: 20rpx;
  box-sizing: border-box;
}

.raw-table__image-col {
  padding-left: 8rpx;
  box-sizing: border-box;
}

.raw-table__image-cell {
  display: flex;
  align-items: center;
  justify-content: center;
}

.raw-table__image {
  width: 64rpx;
  height: 64rpx;
  border-radius: 10rpx;
  border: 2rpx solid #eceef2;
  background: #f8fafc;
}

.raw-table__image-placeholder {
  color: #a1a1aa;
  font-size: 24rpx;
}

@media screen and (max-width: 960px) {
  .business-card--toolbar {
    padding: 30rpx 24rpx 28rpx;
  }

  .toolbar-panel {
    flex-direction: column;
    align-items: stretch;
  }

  .toolbar-actions {
    width: 100%;
  }

  .toolbar-btn {
    flex: 1;
    min-width: 0;
  }

  .business-card--table {
    overflow-x: auto;
  }

  .raw-table {
    min-width: 1520rpx;
  }
}
</style>
