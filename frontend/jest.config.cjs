module.exports = {
  testEnvironment: 'jsdom',
  transform: { '^.+\\.[jt]sx?$': 'babel-jest' },
  setupFilesAfterEnv: ['<rootDir>/src/setupTests.js'],
  // axios 1.x ships ESM by default; point Jest at its CommonJS build
  moduleNameMapper: { '^axios$': '<rootDir>/node_modules/axios/dist/node/axios.cjs' }
};
