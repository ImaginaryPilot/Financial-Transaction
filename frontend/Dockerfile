# Development stage for both dev server and production build
FROM node:20-alpine AS builder
WORKDIR /app

# Copy package files
COPY package.json package-lock.json* yarn.lock* pnpm-lock.yaml* ./

# Install dependencies
RUN npm ci || npm install

# Copy source code
COPY . .

# Build for production
RUN npm run build

# Production stage - serve built files
FROM node:20-alpine
WORKDIR /app

# Install lightweight server
RUN npm install -g serve

# Copy built files from builder
COPY --from=builder /app/dist ./dist

# Expose port for frontend
EXPOSE 5173

# Start the frontend server
CMD ["serve", "-s", "dist", "-l", "5173"]
