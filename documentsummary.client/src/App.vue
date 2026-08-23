<template>
  <div class="app-container">
    <header class="app-header">
      <h1>Document Summary Assistant</h1>
      <p>Upload a PDF or Image to generate an instant AI-powered summary.</p>
    </header>

    <main class="app-layout">
      <!-- Left Panel: Form & Controls -->
      <section class="panel control-panel">
        <div class="upload-box"
             :class="{ 'is-dragging': isDragging }"
             @dragover.prevent="isDragging = true"
             @dragleave.prevent="isDragging = false"
             @drop.prevent="handleDrop"
             @click="$refs.fileInput.click()">
          <input type="file"
                 ref="fileInput"
                 @change="handleFileSelect"
                 accept=".pdf,.png,.jpg,.jpeg"
                 style="display: none;" />
          <div class="upload-icon">📁</div>
          <p class="upload-text">
            Drag & Drop your file here or <span class="browse-link">Browse</span>
          </p>
          <small class="upload-hint">Supports PDF, PNG, JPG</small>

          <div v-if="selectedFile" class="selected-file">
            📄 {{ selectedFile.name }}
          </div>
        </div>

        <!-- 2-Column Controls Grid: Shortened Dropdown + Reset Button -->
        <div class="controls-grid">
          <div class="control-group">
            <label>Summary Length</label>
            <select v-model="summaryLength">
              <option value="short">Short</option>
              <option value="medium">Medium</option>
              <option value="long">Long</option>
            </select>
          </div>

          <div class="control-group">
            <label class="spacer-label">&nbsp;</label>
            <button @click="resetForm"
                    :disabled="!selectedFile && !summary"
                    class="btn btn-secondary">
              Reset
            </button>
          </div>
        </div>

        <div class="action-buttons">
          <button @click="processDocument"
                  :disabled="!selectedFile || isLoading"
                  class="btn btn-primary">
            {{ isLoading ? 'Generating Summary...' : 'Generate Summary' }}
          </button>
        </div>

        <div v-if="errorMessage" class="error-banner">
          ⚠️ {{ errorMessage }}
        </div>
      </section>

      <!-- Right Panel: Summary Result -->
      <section class="panel summary-panel">
        <div v-if="isLoading" class="state-container">
          <div class="spinner"></div>
          <p class="loading-text">Analyzing document with Gemini AI...</p>
        </div>

        <div v-else-if="formattedSummary" class="summary-content">
          <div class="summary-header">
            <h3>Summary Result</h3>
          </div>
          <div class="markdown-body" v-html="formattedSummary"></div>
        </div>

        <div v-else class="state-container empty-state">
          <div class="empty-icon">⚡</div>
          <h3>Ready for Extraction</h3>
          <p>Upload a document on the left and click "Generate Summary" to view key takeaways here.</p>
        </div>
      </section>
    </main>
  </div>
</template>

<script setup>
  import { ref, computed } from 'vue';
  import { marked } from 'marked';
  import { summarizeDocument } from './services/api';

  const selectedFile = ref(null);
  const summaryLength = ref('short');
  const summary = ref('');
  const isLoading = ref(false);
  const errorMessage = ref('');
  const isDragging = ref(false);
  const fileInput = ref(null);

  const formattedSummary = computed(() => {
    return summary.value ? marked.parse(summary.value) : '';
  });

  const handleFileSelect = (e) => {
    if (e.target.files.length > 0) selectedFile.value = e.target.files[0];
  };

  const handleDrop = (e) => {
    isDragging.value = false;
    if (e.dataTransfer.files.length > 0) selectedFile.value = e.dataTransfer.files[0];
  };

  const resetForm = () => {
    selectedFile.value = null;
    summary.value = '';
    errorMessage.value = '';
    if (fileInput.value) fileInput.value.value = '';
  };

  const processDocument = async () => {
    if (!selectedFile.value) return;

    isLoading.value = true;
    summary.value = '';
    errorMessage.value = '';

    try {
      const data = await summarizeDocument(selectedFile.value, summaryLength.value);
      if (data.success) {
        summary.value = data.summary;
      } else {
        errorMessage.value = data.message;
      }
    } catch (err) {
      errorMessage.value = err.response?.data?.message || 'Server error occurred while processing document.';
    } finally {
      isLoading.value = false;
    }
  };
</script>

<style scoped>
  .app-container {
    min-height: 100vh;
    width: 100%;
    background-color: #0f172a;
    padding: 30px 40px;
    box-sizing: border-box;
  }

  .app-header {
    text-align: center;
    margin-bottom: 30px;
  }

    .app-header h1 {
      margin: 0 0 8px 0;
      font-size: 2.2rem;
      color: #ffffff;
    }

    .app-header p {
      margin: 0;
      color: #94a3b8;
      font-size: 1rem;
    }

  /* Responsive Grid */
  .app-layout {
    width: 100%;
    display: grid;
    grid-template-columns: 1fr;
    gap: 25px;
  }

  @media (min-width: 900px) {
    .app-layout {
      grid-template-columns: 420px 1fr;
      align-items: start;
    }
  }

  .panel {
    background-color: #1e293b;
    border: 1px solid #334155;
    border-radius: 12px;
    padding: 24px;
    box-shadow: 0 10px 25px -5px rgba(0, 0, 0, 0.4);
  }

  .upload-box {
    border: 2px dashed #475569;
    background-color: #0f172a;
    border-radius: 8px;
    padding: 30px 20px;
    text-align: center;
    cursor: pointer;
    transition: all 0.2s ease;
  }

    .upload-box:hover, .upload-box.is-dragging {
      border-color: #38bdf8;
      background-color: #1e293b;
    }

  .upload-icon {
    font-size: 2rem;
    margin-bottom: 10px;
  }

  .upload-text {
    margin: 0 0 6px 0;
    color: #e2e8f0;
  }

  .browse-link {
    color: #38bdf8;
    text-decoration: underline;
  }

  .upload-hint {
    color: #64748b;
  }

  .selected-file {
    margin-top: 15px;
    padding: 8px 12px;
    background-color: #334155;
    color: #38bdf8;
    border-radius: 6px;
    font-weight: 600;
    font-size: 0.9rem;
    word-break: break-all;
  }

  /* Side-by-Side 50/50 Layout for Length & Reset */
  .controls-grid {
    display: grid;
    grid-template-columns: 1fr 1fr;
    gap: 15px;
    margin: 20px 0;
    align-items: end;
  }

  .control-group {
    display: flex;
    flex-direction: column;
    gap: 6px;
  }

    .control-group label {
      font-size: 0.8rem;
      font-weight: 600;
      color: #94a3b8;
      text-transform: uppercase;
      letter-spacing: 0.5px;
    }

  .spacer-label {
    user-select: none;
  }

  .control-group select {
    padding: 10px;
    background-color: #0f172a;
    border: 1px solid #334155;
    border-radius: 6px;
    color: #f8fafc;
    font-size: 0.95rem;
    outline: none;
    width: 100%;
  }

  .action-buttons {
    display: flex;
  }

  .btn {
    width: 100%;
    padding: 12px;
    border-radius: 6px;
    border: none;
    font-weight: 600;
    cursor: pointer;
    transition: background-color 0.2s;
  }

  .btn-primary {
    background-color: #0284c7;
    color: white;
  }

    .btn-primary:hover:not(:disabled) {
      background-color: #0369a1;
    }

    .btn-primary:disabled {
      background-color: #334155;
      color: #64748b;
      cursor: not-allowed;
    }

  .btn-secondary {
    background-color: #475569;
    color: white;
  }

    .btn-secondary:hover:not(:disabled) {
      background-color: #334155;
    }

    .btn-secondary:disabled {
      background-color: #1e293b;
      color: #475569;
      border: 1px solid #334155;
      cursor: not-allowed;
    }

  .error-banner {
    margin-top: 15px;
    padding: 12px;
    background-color: #7f1d1d;
    color: #fecaca;
    border-radius: 6px;
    font-size: 0.9rem;
  }

  .summary-panel {
    min-height: 500px;
    display: flex;
    flex-direction: column;
    width: 100%;
  }

  .state-container {
    margin: auto;
    text-align: center;
    padding: 40px 20px;
  }

  .empty-state {
    color: #64748b;
  }

  .empty-icon {
    font-size: 2.5rem;
    margin-bottom: 10px;
  }

  .empty-state h3 {
    margin: 0 0 6px 0;
    color: #94a3b8;
  }

  .loading-text {
    color: #38bdf8;
    margin-top: 15px;
  }

  .spinner {
    width: 36px;
    height: 36px;
    border: 4px solid #334155;
    border-top-color: #38bdf8;
    border-radius: 50%;
    animation: spin 1s linear infinite;
    margin: 0 auto;
  }

  @keyframes spin {
    to {
      transform: rotate(360deg);
    }
  }

  .summary-header h3 {
    margin: 0 0 15px 0;
    padding-bottom: 12px;
    border-bottom: 1px solid #334155;
    color: #38bdf8;
  }

  .markdown-body {
    line-height: 1.7;
    color: #cbd5e1;
  }

    .markdown-body :deep(h1),
    .markdown-body :deep(h2),
    .markdown-body :deep(h3) {
      color: #f8fafc;
      margin-top: 1.2em;
      margin-bottom: 0.6em;
    }

    .markdown-body :deep(ul),
    .markdown-body :deep(ol) {
      padding-left: 20px;
    }

    .markdown-body :deep(li) {
      margin-bottom: 8px;
    }

    .markdown-body :deep(strong) {
      color: #ffffff;
    }
</style>
