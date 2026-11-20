using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using System.Globalization;
using System.Web.Script.Serialization;
using Axure.Constants;
using Axure.Document;
using Axure.DocumentAPI;
using Axure.DocumentModel.Objects;
using Axure.DocumentModel.Expressions;
using Axure.DocumentModel.Interaction;
using Axure.Platform;
using Axure.Platform.Drawing;
using Axure.Generators.Generators;

class BuildAxureRp {
 static string Ax;
 const string Pine="#333333";
 static readonly Dictionary<string,double> Durations=new Dictionary<string,double>();
 static readonly BindingFlags Flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static|BindingFlags.Instance;
 [STAThread] static void Main(string[] args) {
  Ax=Path.GetFullPath(args[0]);
  AppDomain.CurrentDomain.AssemblyResolve += (s,e) => { var p=Path.Combine(Ax,new AssemblyName(e.Name).Name+".dll"); return File.Exists(p) ? Assembly.LoadFrom(p) : null; };
  Environment.SetEnvironmentVariable("PATH",Ax+";"+Environment.GetEnvironmentVariable("PATH"));
  try { Run(args); } catch(Exception e) { for(var ex=e;ex!=null;ex=ex.InnerException) { Console.Error.WriteLine(ex.GetType().Name+" "+ex.Message); try{Console.Error.WriteLine(ex.StackTrace);} catch{} } Environment.ExitCode=1; }
 }
 static void Export(string rp,string target) {
  var doc=RPDocument.Load(rp);
  var file=(ach)typeof(RPDocument).GetFields(Flags).Single(x=>x.FieldType==typeof(ach)).GetValue(doc);
  var root=(x3)Call(file,typeof(ach),"a",typeof(oj),new Type[0]);
  var config=new on(root);
  Call(config,typeof(on),"e",typeof(void),new[]{typeof(string)},target);
  Directory.CreateDirectory(target);
  if(!new HtmlPrototypeGenerator(config).Generate(file)) throw new Exception("Axure HTML export did not finish");
  Console.WriteLine("Exported "+target);
 }
 static object Call(object obj,Type type,string name,Type returns,Type[] parameters,params object[] values) {
  return type.GetMethods(Flags|BindingFlags.DeclaredOnly).Single(m=>m.Name==name && m.ReturnType==returns &&
   m.GetParameters().Select(p=>p.ParameterType).SequenceEqual(parameters)).Invoke(obj,values);
 }
 static Guid Id(ki o) { return (Guid)Call(o,typeof(ki),"a",typeof(Guid),new Type[0]); }
 static ra Owner(ki o) { return (ra)Call(o,typeof(ki),"g",typeof(ra),new Type[0]); }
 static void Style(kr w,PName key,object value) {
  try { Call(w,typeof(kr),"a",typeof(void),new[]{typeof(PName),typeof(object),typeof(bool),typeof(bool)},key,value,false,false); } catch(Exception e) { throw new Exception("Style "+key+" "+value.GetType(),e); }
 }
 static SolidFill Fill(string c) {
  if(c==null) return SolidFill.Transparent;
  var color=System.Drawing.ColorTranslator.FromHtml(c);
  return new SolidFill(AxColor.FromArgb(color.A,color.R,color.G,color.B));
 }
 static void Place(tk d,kr w,string name,int x,int y,int width,int height) {
  w.Name=name; d.DiagramObjects.Add(w); Style(w,PName.LOCATION,new Point(x,y)); Style(w,PName.SIZE,new Size(width,height));
 }
 static VectorShape Box(tk d,string name,int x,int y,int w,int h,string fill=null,int radius=0,string stroke=null,Shape shape=Shape.Rectangle,
  string label="",int font=14,string color=Pine,bool bold=false,bool center=false) {
  var b=new VectorShape(Owner(d),shape,label,VectorLegacyType.None,false);
  Place(d,b,name,x,y,w,h);
  Style(b,PName.FILL,Fill(fill)); Style(b,PName.BORDER_FILL,Fill(stroke)); Style(b,PName.BORDER_WIDTH,stroke==null?0.0:1.0);
  if(radius>0) Style(b,PName.CORNER_RADIUS,(double)radius);
  if(label.Length>0) {
   Style(b,PName.FONT_NAME,"Microsoft YaHei"); Style(b,PName.FONT_SIZE,font*0.75); Style(b,PName.FONT_WEIGHT,bold?700:400);
   Style(b,PName.FORE_GROUND_FILL,Fill(color)); Style(b,PName.VERTICAL_ALIGNMENT,AxStringAlignment.Center);
   Style(b,PName.HORIZONTAL_ALIGNMENT,center?AxStringAlignment.Center:AxStringAlignment.Near);
   foreach(var side in new[]{PName.PADDING_LEFT,PName.PADDING_TOP,PName.PADDING_RIGHT,PName.PADDING_BOTTOM}) Style(b,side,0.0);
  }
  return b;
 }
 static DynamicPanel Panel(tk d,DynamicPanel panel,string name,int x,int y,int w,int h) {
  if(panel==null) panel=new DynamicPanel(Owner(d));
  Place(d,panel,name,x,y,w,h); panel.FitToContent=false; Style(panel,PName.SIZE,new Size(w,h));
  return panel;
 }
 static yf[] States(DynamicPanel panel,params string[] names) {
  if(panel.NumberOfPanelStates>names.Length) panel.RemovePanelStates(panel.PanelStates.Skip(names.Length).ToArray());
  while(panel.NumberOfPanelStates<names.Length) panel.AddPanelState(new ty(Owner(panel).j(),Owner(panel).h(),Owner(panel).kx(),Owner(panel).mi()));
  var all=panel.PanelDiagrams.ToArray();
  for(int i=0;i<names.Length;i++) { all[i].Name=names[i]; all[i].DiagramObjects.Clear(); }
  return all;
 }
 static void SetCases(g4 widget,IxEventType kind,params IxCase[] cases) {
  var w=widget as kr;
  var map=w!=null?w.IxMap:((ok)widget).IxMap;
  var en=(o0)Call(map,typeof(ael),"b",typeof(o0),new[]{typeof(IxEventType)},kind);
  for(int i=0;i<cases.Length;i++) {
   cases[i].IxMap=map;
   var node=Insert(map,en,i,cases[i]);
   IxAction[] actions=Actions[cases[i]];
   for(int j=0;j<actions.Length;j++) Insert(map,node,j,actions[j]);
  }
  widget.UpdateIxMap();
 }
 static o0 Insert(cb map,o0 parent,int index,object item) {
  return (o0)Call(map,typeof(cb),"a",typeof(o0),new[]{typeof(o0),typeof(o0),typeof(int),typeof(object)},null,parent,index,item);
 }
 static Dictionary<IxCase,IxAction[]> Actions;
 static IxCase Case(ki widget,string description,Expr condition,bool newIf,params IxAction[] actions) {
  var c=new IxCase(Owner(widget)){ Description=description, Condition=condition, IsNewIfGroup=newIf, IsEnabled=true };
  Actions.Add(c,actions); return c;
 }
 static aan PathFor(ra o,kr target) {
  return new aan(o,new List<Guid>(),new List<Guid>(),Id(target));
 }
 static IxAction State(ki source,DynamicPanel panel,SetStateType type,int repeatMs=0,yf specific=null,bool loop=true,bool skipFirst=true) {
  var owner=Owner(source);
  var action=new IxSetPanelStateAction(owner,Durations);
  var path=PathFor(owner,panel);
  action.AddPath(path);
  if(specific!=null) action.SetPanelPathToDiagramAssociation(path,(Guid)Call(specific.State,typeof(ra),"i",typeof(Guid),new Type[0]));
  else action.SetPanelPathToStateType(path,type);
  if(type==SetStateType.Next || type==SetStateType.Previous) action.SetLoop(path,loop);
  if(repeatMs>0) { action.SetRepeat(path,true); action.SetRepeatInterval(path,repeatMs); action.SetRepeatSkipFirst(path,skipFirst); }
  return action;
 }
 static IxAction Go(ki source,yo target) {
  var owner=Owner(source);
  return new IxLinkWindowAction(owner) {Target=new IxTarget(owner){TargetPagePackageId=(Guid)Call(target,typeof(ra),"i",typeof(Guid),new Type[0])}};
 }
 static IxAction Move(ki source,DynamicPanel panel,MoveBehavior behavior,int x=0,int y=0,bool animate=false) {
  var owner=Owner(source);
  var action=new IxMoveWidgetAction(owner,Durations){IxMap=((kr)source).IxMap};
  var path=PathFor(owner,panel);
  action.AddPath(path);
  action.SetMoveType(path,behavior);
  if(behavior==MoveBehavior.Location) {
   action.SetXValue(path,x.ToString(CultureInfo.InvariantCulture),new fq()); action.SetYValue(path,y.ToString(CultureInfo.InvariantCulture),new fq());
   if(animate) { action.SetDuration(path,160); action.SetEasing(path,AnimationEasing.Swing); }
  }
  return action;
 }

 static void Run(string[] args) {
  Actions=new Dictionary<IxCase,IxAction[]>();
  System.Windows.Forms.Application.EnableVisualStyles();
  Axure.Platform.Win32.Direct2d.Dx.Init();
  AxPlatform.RegisterPlatformInformation(new Axure.Platform.Win32.W32PlatformInformation());
  AxPlatform.RegisterPlatformServiceProvider(new Axure.Platform.Win32.WxPlatformServices());
  var app=AxPlatform.ApplicationFiles;
  app.GetType().GetProperty("StartupPath").GetSetMethod(true).Invoke(app,new object[]{Ax});
  app.Initialize();
  lk.a(new abf());

  var serializer=new JavaScriptSerializer { MaxJsonLength=Int32.MaxValue, RecursionLimit=128 };
  string json=File.ReadAllText(args[1]);
  CheckFields(serializer.DeserializeObject(json),typeof(ProjectSpec),"$");
  var spec=serializer.Deserialize<ProjectSpec>(json);
  Require(spec!=null && spec.pages!=null && spec.pages.Count>0,"Provide at least one page.");
  var file=new ach();
  oj.a(file,(xt)1,spec.title??"Prototype");
  var root=(oj)Call(file,typeof(ach),"a",typeof(oj),new Type[0]);
  var sitemap=new pg(root);
  root.a(sitemap);
  var tree=(r3)Call(sitemap,typeof(cb),"a",typeof(r3),new Type[0]);
  var pages=new Dictionary<string,yo>(StringComparer.Ordinal);
  var pageNames=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
  var pageNodes=new Dictionary<string,o0>(StringComparer.Ordinal);
  var siblingCounts=new Dictionary<o0,int>();
  foreach(var p in spec.pages) {
   Require(!String.IsNullOrWhiteSpace(p.id) && !String.IsNullOrWhiteSpace(p.name),"Page id/name missing.");
   Require(pageNames.Add(p.name),"Duplicate page name: "+p.name);
   var page=new yo(root,null);
   var id=PackageId(page);
   Require(id!=Guid.Empty,"Missing native page ID.");
   root.a(id,"Axure:Page",p.name);
   o0 parent=tree;
   if(p.parent!=null) Require(pageNodes.TryGetValue(p.parent,out parent),"Parent page must appear earlier: "+p.parent);
   int count;
   siblingCounts.TryGetValue(parent,out count);
   var node=Insert(sitemap,parent,count,id);
   siblingCounts[parent]=count+1;
   sitemap.c1(node,p.name);
   pageNodes.Add(p.id,node);
   pages.Add(p.id,page);
  }
  var path=Path.GetDirectoryName(Path.GetFullPath(args[1]));
  foreach(var p in spec.pages) {
   var page=pages[p.id];
   var widgets=new Dictionary<string,kr>(StringComparer.Ordinal);
   var states=new Dictionary<DynamicPanel,Dictionary<string,yf>>();
   var eventSources=new List<Tuple<g4,List<EventSpec>>>();
   if(p.width>0 && p.height>0)
    Box(page.Diagram,"Background",0,0,p.width,p.height,p.background??"#FFFFFF");
   AddWidgets(page.Diagram,p.widgets,path,widgets,states,eventSources);
   eventSources.Add(Tuple.Create((g4)page,p.events));
   foreach(var source in eventSources)
    Bind(source.Item1,source.Item2,widgets,states,pages);
   foreach(var panel in states)
    foreach(var state in panel.Key.PanelStates) Store(file,state);
   Store(file,page);
  }
  Store(file,root);
  var document=RPDocument.Load(file);
  var temporary=Path.Combine(Path.GetDirectoryName(args[2]),Guid.NewGuid().ToString("N")+".rp");
  try {
   RPDocument.Save(document,temporary);
   var reopened=RPDocument.Load(temporary);
   var reopenedPages=new Dictionary<string,RPDiagramPackage>(StringComparer.Ordinal);
   CheckTree(reopened,reopened.Sitemap.RootNodes,null,spec.pages,reopenedPages);
   Require(reopenedPages.Count==spec.pages.Count,"Page count changed after reopening.");
   foreach(var p in spec.pages) CheckSaved(reopenedPages[p.id].Diagram.Widgets,p.widgets);
   if(args.Length>3 && !String.IsNullOrWhiteSpace(args[3])) Export(temporary,args[3]);
   File.Move(temporary,args[2]);
  } finally { if(File.Exists(temporary)) File.Delete(temporary); }
  Console.WriteLine("Saved "+args[2]);
 }
 static void CheckFields(object value,Type type,string path) {
  if(value==null) return;
  if(type.IsGenericType && type.GetGenericTypeDefinition()==typeof(List<>)) {
   var list=value as System.Collections.IList;
   Require(list!=null,"Expected an array at "+path);
   for(int i=0;i<list.Count;i++) CheckFields(list[i],type.GetGenericArguments()[0],path+"["+i+"]");
   return;
  }
  if(type==typeof(string) || type==typeof(int) || type==typeof(bool)) {
   Require(type.IsInstanceOfType(value),"Expected "+type.Name+" at "+path);
   return;
  }
  var fields=value as Dictionary<string,object>;
  Require(fields!=null,"Expected an object at "+path);
  foreach(var field in fields) {
   var member=type.GetProperty(field.Key);
   Require(member!=null,"Unknown field "+path+"."+field.Key);
   CheckFields(field.Value,member.PropertyType,path+"."+field.Key);
  }
 }
 static T Lookup<T>(Dictionary<string,T> values,string id,string category) {
  T found;
  if(id==null || !values.TryGetValue(id,out found)) throw new InvalidDataException("Unknown "+category+": "+id);
  return found;
 }
 static Guid PackageId(ra model) {
  return (Guid)Call(model,typeof(ra),"i",typeof(Guid),new Type[0]);
 }
 static void Store(ach file,ra model) {
  Call(file,typeof(ach),"a",typeof(void),new[]{typeof(ra),typeof(Stream)},model,null);
 }
 static void Require(bool condition,string problem) {
  if(!condition) throw new InvalidDataException(problem);
 }
 static void CheckTree(RPDocument document,IEnumerable<RPTreeMapNode> nodes,string parent,
  List<PageSpec> pages,Dictionary<string,RPDiagramPackage> result) {
  var found=nodes.ToArray();
  var expected=pages.Where(p=>p.parent==parent).ToArray();
  Require(found.Length==expected.Length,"Page tree differs after reopening.");
  for(int i=0;i<found.Length;i++) {
   var actual=(RPDiagramPackage)document.LoadPackage((RPPackageHandle)found[i].NodeValue);
   Require(actual!=null && actual.PackageName==expected[i].name,"Cannot reopen page "+expected[i].name);
   result.Add(expected[i].id,actual);
   CheckTree(document,found[i].ChildNodes,expected[i].id,pages,result);
  }
 }
 static void CheckSaved(IEnumerable<RPWidget> visible,List<WidgetSpec> specification) {
  foreach(var wanted in specification??new List<WidgetSpec>()) {
   var widget=visible.SingleOrDefault(item=>item.Name==wanted.name);
   Require(widget!=null,"Missing saved widget: "+wanted.name);
   if(wanted.type!="panel") continue;
   var panel=(Axure.DocumentAPI.Widgets.RPDynamicPanel)widget;
   var loaded=panel.PanelStates.ToArray();
   Require(loaded.Length==wanted.states.Count,"Missing saved states: "+wanted.name);
   for(int i=0;i<loaded.Length;i++) {
    Require(loaded[i].DiagramName==wanted.states[i].name,"Missing saved state name: "+wanted.states[i].name);
    CheckSaved(loaded[i].Widgets,wanted.states[i].widgets);
   }
  }
 }
 static void AddWidgets(tk diagram,List<WidgetSpec> specs,string assets,Dictionary<string,kr> widgets,
  Dictionary<DynamicPanel,Dictionary<string,yf>> states,List<Tuple<g4,List<EventSpec>>> events) {
  var names=new HashSet<string>(StringComparer.Ordinal);
  foreach(var w in specs??new List<WidgetSpec>()) {
   Require(w!=null && !String.IsNullOrWhiteSpace(w.id) && !String.IsNullOrWhiteSpace(w.name)
    && w.width>0 && w.height>0,"Each widget needs id, name, positive width and height.");
   Require(names.Add(w.name),"Duplicate widget name in a diagram: "+w.name);
   kr widget;
   switch(w.type) {
    case "shape":
    case "text":
     Shape shape=Shape.Rectangle;
     if(w.shape!=null) {
      Require(Enum.TryParse<Shape>(w.shape,true,out shape) && Enum.IsDefined(typeof(Shape),shape),"Unknown shape: "+w.shape);
     }
     widget=Box(diagram,w.name,w.x,w.y,w.width,w.height,w.fill,w.radius,w.stroke,shape,
      w.text??"",w.fontSize>0?w.fontSize:14,w.color??Pine,w.bold,w.center);
     break;
    case "input":
    case "textarea":
     PlainTextObject field=w.type=="input"?(PlainTextObject)new TextBox(Owner(diagram)):new TextArea(Owner(diagram));
     Place(diagram,field,w.name,w.x,w.y,w.width,w.height);
     field.Text=w.text??"";
     field.PlaceholderText=w.placeholder??"";
     if(w.fill!=null) Style(field,PName.FILL,Fill(w.fill));
     if(w.stroke!=null) Style(field,PName.BORDER_FILL,Fill(w.stroke));
     if(w.fontSize>0) Style(field,PName.FONT_SIZE,w.fontSize*0.75);
     widget=field;
     break;
    case "droplist":
    case "listbox":
     Require(w.options!=null && w.options.Count>0 && w.selectedIndex>=0 && w.selectedIndex<w.options.Count,
      "List widget requires options and a valid selectedIndex: "+w.id);
     ListObject list=w.type=="droplist"?(ListObject)new ComboBox(Owner(diagram)):new ListBox(Owner(diagram));
     Place(diagram,list,w.name,w.x,w.y,w.width,w.height);
     list.Options=w.options.Select((value,i)=>new ab5(Owner(diagram),value,i==w.selectedIndex)).ToList();
     widget=list;
     break;
    case "checkbox":
    case "radio":
     SelectionButton option=w.type=="checkbox"?(SelectionButton)new Checkbox(Owner(diagram)):new RadioButton(Owner(diagram));
     Place(diagram,option,w.name,w.x,w.y,w.width,w.height);
     option.Text=w.text??"";
     option.Selected=w.selected;
     if(option is RadioButton) ((RadioButton)option).RadioGroup=w.radioGroup??"";
     widget=option;
     break;
    case "image":
     Require(!String.IsNullOrWhiteSpace(w.src),"Image src required: "+w.id);
     var source=Path.GetFullPath(Path.Combine(assets,w.src));
     var image=new ImageBox(Owner(diagram));
     Place(diagram,image,w.name,w.x,w.y,w.width,w.height);
     image.Image=new adc(new MemoryStream(File.ReadAllBytes(source)),Path.GetFileName(source));
     image.FitToImage=false;
     Style(image,PName.SIZE,new Size(w.width,w.height));
     if(w.radius>0) Style(image,PName.CORNER_RADIUS,(double)w.radius);
     widget=image;
     break;
    case "panel":
     Require(w.states!=null && w.states.Count>0,"Panel requires states: "+w.id);
     Require(w.states.All(s=>!String.IsNullOrWhiteSpace(s.id) && !String.IsNullOrWhiteSpace(s.name)) &&
      w.states.Select(s=>s.name).Distinct().Count()==w.states.Count,"Each panel state needs id and unique name: "+w.id);
     var panel=Panel(diagram,null,w.name,w.x,w.y,w.width,w.height);
     var diagrams=States(panel,w.states.Select(s=>s.name).ToArray());
     states.Add(panel,new Dictionary<string,yf>());
     for(int i=0;i<diagrams.Length;i++) {
      states[panel].Add(w.states[i].id,diagrams[i]);
      AddWidgets(diagrams[i],w.states[i].widgets,assets,widgets,states,events);
     }
     widget=panel;
     break;
    default: throw new InvalidDataException("Unsupported widget type: "+w.type);
   }
   widgets.Add(w.id,widget);
   events.Add(Tuple.Create((g4)widget,w.events));
  }
 }
 static void Bind(g4 source,List<EventSpec> spec,Dictionary<string,kr> widgets,
  Dictionary<DynamicPanel,Dictionary<string,yf>> states,Dictionary<string,yo> pages) {
  var types=new Dictionary<string,IxEventType> {
   {"load",IxEventType.OnLoad},{"click",IxEventType.OnClick},{"swipeLeft",IxEventType.OnSwipeLeft},
   {"swipeRight",IxEventType.OnSwipeRight},{"drag",IxEventType.OnDrag},{"dragEnd",IxEventType.OnDragDrop},
   {"textChanged",IxEventType.OnTextChange},{"selectionChanged",IxEventType.OnSelectionChange},
   {"selectedChanged",IxEventType.OnSelectedChange}
  };
  var bound=new HashSet<IxEventType>();
  var origin=(ki)source;
  foreach(var e in spec??new List<EventSpec>()) {
   IxEventType kind;
   Require(types.TryGetValue(e.eventType??"",out kind),"Unsupported event: "+e.eventType);
   bool gesture=e.eventType=="swipeLeft" || e.eventType=="swipeRight" || e.eventType=="drag" || e.eventType=="dragEnd";
   Require(!gesture || source is DynamicPanel,"Gesture events require a dynamic panel: "+e.eventType);
   Require(!(source is yo) || kind==IxEventType.OnLoad,"Pages support only the load event.");
   if(kind==IxEventType.OnTextChange) Require(source is TextBox || source is TextArea,"textChanged requires an input or textarea.");
   if(kind==IxEventType.OnSelectionChange) Require(source is ListObject,"selectionChanged requires a list widget.");
   if(kind==IxEventType.OnSelectedChange) Require(source is SelectionButton,"selectedChanged requires a checkbox or radio.");
   Require(bound.Add(kind),"Duplicate event: "+e.eventType);
   Require(e.cases!=null && e.cases.Count>0,"Event cases required.");
   var cases=new List<IxCase>();
   for(int index=0;index<e.cases.Count;index++) {
    var c=e.cases[index];
    Require(c.actions!=null && c.actions.Count>0,"Actions required for each case.");
    Expr condition=null;
    if(c.withinX!=null) {
     Require(source is DynamicPanel && c.withinX.tolerance>=0,"withinX requires a panel and a nonnegative tolerance.");
     var owner=Owner(origin);
     condition=new BinaryExpr(owner,LogicalComparison.LessThanEqualTo,
      new StringLiteral(owner,"[[Math.abs(This.x - "+c.withinX.x.ToString(CultureInfo.InvariantCulture)+")]]",new fq(),null,null),
      new StringLiteral(owner,c.withinX.tolerance.ToString(CultureInfo.InvariantCulture),new fq(),null,null));
    } else Require(index==e.cases.Count-1,"Unconditional case must appear last.");
    var actions=c.actions.Select(a=>Action(origin,a,widgets,states,pages)).ToArray();
    cases.Add(Case(origin,c.name??("Case "+(index+1)),condition,index==0,actions));
   }
   SetCases(source,kind,cases.ToArray());
  }
 }
 static IxAction Action(ki source,ActionSpec spec,Dictionary<string,kr> widgets,
  Dictionary<DynamicPanel,Dictionary<string,yf>> states,Dictionary<string,yo> pages) {
  if(spec.type=="link") return Go(source,Lookup(pages,spec.target,"page target"));
  if(spec.type=="show" || spec.type=="hide" || spec.type=="toggle") {
   var owner=Owner(source);
   var mode=spec.type=="show"?FadeActionType.Show:spec.type=="hide"?FadeActionType.Hide:FadeActionType.Toggle;
   var fade=new IxFadeWidgetAction(owner,mode,Durations);
   var path=PathFor(owner,Lookup(widgets,spec.target,"widget target"));
   fade.AddPath(path);
   fade.SetFadeAction(path,mode);
   return fade;
  }
  if(spec.type=="wait") {
   Require(spec.ms>0,"Wait ms must be positive.");
   return new IxWaitAction(Owner(source)){WaitTime=spec.ms};
  }
  if(spec.type=="moveX" || spec.type=="moveTo") {
   Require(source is kr,"Movement actions require a widget event.");
   return Move(source,(DynamicPanel)Lookup(widgets,spec.target,"widget target"),spec.type=="moveX"?MoveBehavior.DragX:MoveBehavior.Location,spec.x,spec.y,spec.animate);
  }
  Require(spec.type=="setState","Unknown action: "+spec.type);
  Require(spec.repeatMs>=0,"repeatMs must be nonnegative.");
  var panel=(DynamicPanel)Lookup(widgets,spec.target,"widget target");
  switch(spec.state) {
   case "next": return State(source,panel,SetStateType.Next,spec.repeatMs,loop:spec.loop,skipFirst:spec.delayFirst);
   case "previous": return State(source,panel,SetStateType.Previous,spec.repeatMs,loop:spec.loop,skipFirst:spec.delayFirst);
   case "stop": return State(source,panel,SetStateType.Current);
   default: return State(source,panel,SetStateType.Diagram,specific:Lookup(states[panel],spec.state,"panel state"));
  }
 }
}
public class ProjectSpec {
 public string title {get;set;}
 public List<PageSpec> pages {get;set;}
}
public class PageSpec {
 public string parent {get;set;}
 public string id {get;set;}
 public string name {get;set;}
 public int width {get;set;}
 public int height {get;set;}
 public string background {get;set;}
 public List<WidgetSpec> widgets {get;set;}
 public List<EventSpec> events {get;set;}
}
public class WidgetSpec {
 public string type {get;set;}
 public string id {get;set;}
 public string name {get;set;}
 public int x {get;set;}
 public int y {get;set;}
 public int width {get;set;}
 public int height {get;set;}
 public string text {get;set;}
 public string shape {get;set;}
 public int fontSize {get;set;}
 public string color {get;set;}
 public string fill {get;set;}
 public string stroke {get;set;}
 public int radius {get;set;}
 public string src {get;set;}
 public string placeholder {get;set;}
 public List<string> options {get;set;}
 public int selectedIndex {get;set;}
 public bool selected {get;set;}
 public string radioGroup {get;set;}
 public bool bold {get;set;}
 public bool center {get;set;}
 public List<StateSpec> states {get;set;}
 public List<EventSpec> events {get;set;}
}
public class StateSpec {
 public string id {get;set;}
 public string name {get;set;}
 public List<WidgetSpec> widgets {get;set;}
}
public class EventSpec {
 public string eventType {get;set;}
 public List<CaseSpec> cases {get;set;}
}
public class CaseSpec {
 public string name {get;set;}
 public WithinSpec withinX {get;set;}
 public List<ActionSpec> actions {get;set;}
}
public class WithinSpec {
 public int x {get;set;}
 public int tolerance {get;set;}
}
public class ActionSpec {
 public string type {get;set;}
 public string target {get;set;}
 public string state {get;set;}
 public int repeatMs {get;set;}
 public int ms {get;set;}
 public bool loop {get;set;}
 public bool delayFirst {get;set;}
 public int x {get;set;}
 public int y {get;set;}
 public bool animate {get;set;}
}
