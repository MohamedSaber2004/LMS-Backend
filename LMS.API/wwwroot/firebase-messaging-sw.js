importScripts("https://cdn.jsdelivr.net/npm/firebase@10.14.1/firebase-app-compat.js");
importScripts("https://cdn.jsdelivr.net/npm/firebase@10.14.1/firebase-messaging-compat.js");

firebase.initializeApp({
    apiKey: "AIzaSyAxv7UqkjhTKNhSuw-uKfb0Rm1BYf_5ng8",
    authDomain: "lms-innovation-13f2f.firebaseapp.com",
    projectId: "lms-innovation-13f2f",
    storageBucket: "lms-innovation-13f2f.firebasestorage.app",
    messagingSenderId: "738564815147",
    appId: "1:738564815147:web:d717e72510a565f181ed6e"
});

const messaging = firebase.messaging();

messaging.onBackgroundMessage((payload) => {
    const title = payload.notification?.title || payload.data?.title || "LMS Notification";
    const options = {
        body: payload.notification?.body || payload.data?.body || "",
        data: payload.data
    };
    self.registration.showNotification(title, options);
});
