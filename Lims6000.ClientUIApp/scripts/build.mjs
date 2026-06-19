#!/usr/bin/env node
import { build } from 'vite';

// Suppress the CJS deprecation warning
const originalWarn = console.warn;
console.warn = (...args) => {
  if (args[0]?.includes?.('CJS build of Vite')) {
    return;
  }
  originalWarn.apply(console, args);
};

// Run the build
build().then(() => {
  console.warn = originalWarn;
}).catch((err) => {
  console.warn = originalWarn;
  console.error(err);
  process.exit(1);
});