connection.on("NewMessage", function (UserId, Text, Fecha, Name, Picture, ChatId, Time, Date, Url, Where) {
    shoNotificationMessageCh(Text, Name, Where, Picture, Url);
});
