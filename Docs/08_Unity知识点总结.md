# 从 C++ 读 Unity
1. RedCharacter 的 protected m_Rigidbody2D 供本类和子类访问，和 C++ 类似。private 限本类，public 可跨类调用。RunnerSkills 的 Cooldown 允许外部读、仅内部写。SerializeField 让符合条件的非公开字段参与 Unity 序列化（Serialization），可在检查器（Inspector）绑定，无须公开写权限。
2. MonoBehaviour 是引擎调度的组件基类。RedCharacter.Awake 添加技能，技能 Awake 缓存 GetComponent 返回的同物体引用，Start 创建界面。Update 读按键边沿，FixedUpdate 可能一帧零次或多次，LateUpdate 采样姿态。GetComponent 像按类型查表，返回的是托管引用，不能当 C++ 指针做算术。
3. TerrainGenerator.CreateBlock 用 Instantiate 克隆预制体（Prefab）及引用关系。new RunnerTrail 调普通构造函数，new GameObject 是 Unity 特殊封装，技能组件须 AddComponent。SetActive(false) 停整个面板层级，残影只关闭 Renderer，避免关闭源角色。
4. Queue 是先进先出队列，原 ObjectPool 用 Dequeue 取收集物。Stack 后进先出，适合最近归还优先。List 类似 vector，可索引，扩容会分配。这里每次淡出都要遍历少量槽位，所以用数组和 life 标记，避免维护两套容器。C# 数组有长度和边界检查，引用数组不包含对象本体。
5. ScriptableObject 是可共享的资源对象。RunnerTuning 保存默认参数。把 Used 写在资源里会让多个角色共享跳数。readonly 数组只禁止换引用，元素仍可改。
6. 委托（Delegate）类似带目标对象的类型安全函数指针，事件（Event）限制外部触发。GameManager.OnReset 广播重开。静态订阅可能留住场景对象，应在销毁时退订。技能条只有一个消费者，直接读取属性。
7. 垃圾回收（Garbage Collection，GC）跟踪可达对象，和 C++ 离开作用域析构不同。每帧拼字符串、反复查询组件数组、频繁克隆都可能增加开销。DashHud 只在十分秒变化时格式化，仍会分配。Unity 原生对象还需 Destroy 或场景卸载。
