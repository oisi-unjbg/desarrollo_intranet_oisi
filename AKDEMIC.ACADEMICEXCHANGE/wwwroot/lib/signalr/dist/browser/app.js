//var connection = new signalR
//    .HubConnectionBuilder()
//    .withUrl(_app.constants.hubs.akdemic.clientProxy.url)
//    .build();
//
//connection.on(_app.constants.hubs.akdemic.clientProxy.method.notification.chat.succesSendMessage, function () {
//    Notifications.push({ text, stateText, readDate, isRead, id, backgroundStateClass, url, sound });
//    Notifications.load_slopes();
//});
//connection.on(_app.constants.hubs.akdemic.clientProxy.method.notification.chat, function () {
//    Notifications.push({ text, stateText, readDate, isRead, id, backgroundStateClass, url, sound });
//    Notifications.load_slopes();
//});
//connection
//    .start()
//    .then(function () { });
"use strict";

var connection = new signalR.HubConnectionBuilder().withUrl("/Akdemic").build();

//Disable send button until connection is established
document.getElementById("sendButton").disabled = true;

connection.on("ReceiveMessage", function (user, message) {
    var msg = message.replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/>/g, "&gt;");
    var encodedMsg = user + " says " + msg;
    var li = document.createElement("li");
    li.textContent = encodedMsg;
    document.getElementById("messagesList").appendChild(li);
});

connection.start().then(function () {
    document.getElementById("sendButton").disabled = false;
});
//.catch(function (err) {
//    return console.error(err.toString());
//});

document.getElementById("sendButton").addEventListener("click", function (event) {   
    var id = $('.card-message.active').data("id");

    var message =$('.m-messenger__form-input').val();
    connection.invoke("SendMessage", id, message);
    //.catch(function (err) {
    //    return console.error(err.toString());
    //});
    event.preventDefault();
});